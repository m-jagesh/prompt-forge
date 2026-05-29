#!/bin/bash
#####################################################################
# Migration Deployment Script for PromptVault Production Database
#####################################################################
# This script applies EF Core migrations to the PostgreSQL database
# Usage: ./apply-migrations.sh [--dry-run] [--rollback]
#####################################################################

set -e  # Exit on error

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Configuration
PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
DATA_PROJECT="$PROJECT_DIR/PromptVault.Data"
API_PROJECT="$PROJECT_DIR/PromptVault.Api"
BACKUP_DIR="$PROJECT_DIR/deployment/backups"
DRY_RUN=false
ROLLBACK=false

# Parse arguments
for arg in "$@"; do
    case $arg in
        --dry-run)
            DRY_RUN=true
            shift
            ;;
        --rollback)
            ROLLBACK=true
            shift
            ;;
        *)
            ;;
    esac
done

# Print header
echo -e "${BLUE}========================================${NC}"
echo -e "${BLUE}PromptVault Migration Deployment${NC}"
echo -e "${BLUE}========================================${NC}"
echo ""

# Check if .NET is installed
if ! command -v dotnet &> /dev/null; then
    echo -e "${RED}Error: .NET SDK is not installed${NC}"
    exit 1
fi

# Check if EF Core tools are installed
if ! dotnet ef --version &> /dev/null; then
    echo -e "${YELLOW}Warning: EF Core tools not found. Installing...${NC}"
    dotnet tool install --global dotnet-ef
fi

# Verify projects exist
if [ ! -d "$DATA_PROJECT" ]; then
    echo -e "${RED}Error: Data project not found at $DATA_PROJECT${NC}"
    exit 1
fi

if [ ! -d "$API_PROJECT" ]; then
    echo -e "${RED}Error: API project not found at $API_PROJECT${NC}"
    exit 1
fi

# Create backup directory
mkdir -p "$BACKUP_DIR"

echo -e "${BLUE}Configuration:${NC}"
echo "  Data Project: $DATA_PROJECT"
echo "  API Project: $API_PROJECT"
echo "  Backup Directory: $BACKUP_DIR"
echo "  Dry Run: $DRY_RUN"
echo "  Rollback: $ROLLBACK"
echo ""

# Function to backup database
backup_database() {
    echo -e "${YELLOW}Creating database backup...${NC}"
    
    # Check if connection string is available
    if [ -z "$DB_HOST" ] || [ -z "$DB_NAME" ] || [ -z "$DB_USER" ]; then
        echo -e "${YELLOW}Warning: Database credentials not set in environment variables${NC}"
        echo -e "${YELLOW}Skipping backup. Set DB_HOST, DB_NAME, DB_USER, DB_PASSWORD to enable backups${NC}"
        return 0
    fi
    
    BACKUP_FILE="$BACKUP_DIR/backup_$(date +%Y%m%d_%H%M%S).sql"
    
    PGPASSWORD="$DB_PASSWORD" pg_dump \
        -h "$DB_HOST" \
        -U "$DB_USER" \
        -d "$DB_NAME" \
        -F p \
        -f "$BACKUP_FILE" 2>/dev/null || {
        echo -e "${YELLOW}Warning: pg_dump not available. Backup skipped.${NC}"
        return 0
    }
    
    echo -e "${GREEN}✓ Backup created: $BACKUP_FILE${NC}"
}

# Function to check pending migrations
check_pending_migrations() {
    echo -e "${BLUE}Checking for pending migrations...${NC}"
    
    PENDING=$(dotnet ef migrations list \
        --project "$DATA_PROJECT" \
        --startup-project "$API_PROJECT" \
        --no-build \
        2>/dev/null | grep -c "Pending" || true)
    
    if [ "$PENDING" -eq 0 ]; then
        echo -e "${GREEN}✓ No pending migrations${NC}"
        return 1
    else
        echo -e "${YELLOW}Found $PENDING pending migration(s)${NC}"
        return 0
    fi
}

# Function to apply migrations
apply_migrations() {
    echo -e "${BLUE}Applying migrations...${NC}"
    
    if [ "$DRY_RUN" = true ]; then
        echo -e "${YELLOW}[DRY RUN] Would apply migrations:${NC}"
        dotnet ef migrations script \
            --project "$DATA_PROJECT" \
            --startup-project "$API_PROJECT" \
            --idempotent
        return 0
    fi
    
    dotnet ef database update \
        --project "$DATA_PROJECT" \
        --startup-project "$API_PROJECT" \
        --verbose
    
    if [ $? -eq 0 ]; then
        echo -e "${GREEN}✓ Migrations applied successfully${NC}"
    else
        echo -e "${RED}✗ Migration failed${NC}"
        exit 1
    fi
}

# Function to rollback last migration
rollback_migration() {
    echo -e "${YELLOW}Rolling back last migration...${NC}"
    
    # Get the previous migration name
    LAST_MIGRATION=$(dotnet ef migrations list \
        --project "$DATA_PROJECT" \
        --startup-project "$API_PROJECT" \
        --no-build \
        2>/dev/null | grep "Applied" | tail -n 2 | head -n 1 | awk '{print $1}')
    
    if [ -z "$LAST_MIGRATION" ]; then
        echo -e "${RED}Error: No previous migration found${NC}"
        exit 1
    fi
    
    echo "Rolling back to: $LAST_MIGRATION"
    
    if [ "$DRY_RUN" = true ]; then
        echo -e "${YELLOW}[DRY RUN] Would rollback to migration: $LAST_MIGRATION${NC}"
        return 0
    fi
    
    dotnet ef database update "$LAST_MIGRATION" \
        --project "$DATA_PROJECT" \
        --startup-project "$API_PROJECT" \
        --verbose
    
    if [ $? -eq 0 ]; then
        echo -e "${GREEN}✓ Rollback successful${NC}"
    else
        echo -e "${RED}✗ Rollback failed${NC}"
        exit 1
    fi
}

# Main execution
echo -e "${BLUE}Starting migration process...${NC}"
echo ""

if [ "$ROLLBACK" = true ]; then
    # Rollback mode
    rollback_migration
else
    # Normal migration mode
    if check_pending_migrations; then
        if [ "$DRY_RUN" = false ]; then
            backup_database
        fi
        apply_migrations
    else
        echo -e "${GREEN}Database is up to date!${NC}"
    fi
fi

echo ""
echo -e "${GREEN}========================================${NC}"
echo -e "${GREEN}Migration process completed${NC}"
echo -e "${GREEN}========================================${NC}"
