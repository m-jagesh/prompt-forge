#!/bin/bash
set -euo pipefail

# PromptVault Database Migration Script
# This script runs EF Core migrations against the production database

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_ROOT="$(cd "$SCRIPT_DIR/../.." && pwd)"
API_PROJECT="$PROJECT_ROOT/PromptVault.Api"
DATA_PROJECT="$PROJECT_ROOT/PromptVault.Data"

echo "=================================================="
echo "PromptVault Database Migration"
echo "=================================================="
echo "Project Root: $PROJECT_ROOT"
echo "API Project: $API_PROJECT"
echo "Data Project: $DATA_PROJECT"
echo "=================================================="

# Function to log messages
log() {
    echo "[$(date +'%Y-%m-%d %H:%M:%S')] $1"
}

# Main migration function
main() {
    log "Starting database migration..."
    
    # Check if projects exist
    if [ ! -d "$API_PROJECT" ]; then
        log "ERROR: API project not found at $API_PROJECT"
        exit 1
    fi
    
    if [ ! -d "$DATA_PROJECT" ]; then
        log "ERROR: Data project not found at $DATA_PROJECT"
        exit 1
    fi
    
    # Check if EF Core tools are installed
    if ! dotnet ef --version &> /dev/null; then
        log "ERROR: EF Core tools not found. Installing..."
        dotnet tool install --global dotnet-ef
    fi
    
    log "Running migrations..."
    cd "$PROJECT_ROOT"
    
    # Run migrations
    dotnet ef database update \
        --project "$DATA_PROJECT" \
        --startup-project "$API_PROJECT" \
        --verbose
    
    MIGRATION_STATUS=$?
    
    if [ $MIGRATION_STATUS -eq 0 ]; then
        log "=================================================="
        log "Database migration completed successfully!"
        log "=================================================="
    else
        log "ERROR: Database migration failed with exit code $MIGRATION_STATUS"
        exit $MIGRATION_STATUS
    fi
}

# Execute main function
main
