#!/bin/bash
set -euo pipefail

# PromptVault API Deployment Script
# This script deploys the .NET API to a Linux VPS with systemd service management

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_ROOT="$(cd "$SCRIPT_DIR/../.." && pwd)"
DEPLOY_DIR="/opt/promptvault"
SERVICE_NAME="promptvault-api"
BACKUP_DIR="/opt/promptvault/backups"
BUILD_CONFIG="Release"

echo "=================================================="
echo "PromptVault API Deployment"
echo "=================================================="
echo "Project Root: $PROJECT_ROOT"
echo "Deploy Directory: $DEPLOY_DIR"
echo "Build Configuration: $BUILD_CONFIG"
echo "=================================================="

# Function to log messages
log() {
    echo "[$(date +'%Y-%m-%d %H:%M:%S')] $1"
}

# Function to create backup
create_backup() {
    log "Creating backup of current deployment..."
    TIMESTAMP=$(date +'%Y%m%d_%H%M%S')
    BACKUP_PATH="$BACKUP_DIR/backup_$TIMESTAMP"
    
    mkdir -p "$BACKUP_DIR"
    
    if [ -d "$DEPLOY_DIR/backend" ]; then
        cp -r "$DEPLOY_DIR/backend" "$BACKUP_PATH"
        log "Backup created at $BACKUP_PATH"
    else
        log "No existing deployment found, skipping backup"
    fi
}

# Function to build the application
build_application() {
    log "Building application in $BUILD_CONFIG mode..."
    cd "$PROJECT_ROOT"
    dotnet build -c "$BUILD_CONFIG" --no-restore
    log "Build completed successfully"
}

# Function to run migrations
run_migrations() {
    log "Running database migrations..."
    bash "$SCRIPT_DIR/migrate.sh"
}

# Function to stop service
stop_service() {
    log "Stopping $SERVICE_NAME service..."
    if systemctl is-active --quiet "$SERVICE_NAME"; then
        sudo systemctl stop "$SERVICE_NAME"
        log "Service stopped"
    else
        log "Service is not running"
    fi
}

# Function to copy files
copy_files() {
    log "Copying files to deployment directory..."
    sudo mkdir -p "$DEPLOY_DIR/backend"
    sudo cp -r "$PROJECT_ROOT"/* "$DEPLOY_DIR/backend/"
    sudo chown -R promptvault:promptvault "$DEPLOY_DIR/backend"
    log "Files copied successfully"
}

# Function to start service
start_service() {
    log "Starting $SERVICE_NAME service..."
    sudo systemctl start "$SERVICE_NAME"
    log "Service started"
}

# Function to verify deployment
verify_deployment() {
    log "Verifying deployment..."
    sleep 5
    
    if systemctl is-active --quiet "$SERVICE_NAME"; then
        log "Service is active"
        
        # Health check
        HEALTH_URL="http://localhost:5000/api/v1/health"
        HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" "$HEALTH_URL" || echo "000")
        
        if [ "$HTTP_CODE" = "200" ]; then
            log "Health check passed (HTTP $HTTP_CODE)"
            return 0
        else
            log "ERROR: Health check failed (HTTP $HTTP_CODE)"
            return 1
        fi
    else
        log "ERROR: Service failed to start"
        return 1
    fi
}

# Function to rollback on failure
rollback_on_failure() {
    log "ERROR: Deployment failed, initiating rollback..."
    bash "$SCRIPT_DIR/rollback.sh"
    exit 1
}

# Main deployment flow
main() {
    log "Starting deployment process..."
    
    # Pre-deployment checks
    if [ ! -d "$PROJECT_ROOT" ]; then
        log "ERROR: Project root not found at $PROJECT_ROOT"
        exit 1
    fi
    
    if ! command -v dotnet &> /dev/null; then
        log "ERROR: .NET SDK not found. Please install .NET 8"
        exit 1
    fi
    
    # Create backup
    create_backup
    
    # Build application
    build_application || { log "ERROR: Build failed"; exit 1; }
    
    # Stop service
    stop_service
    
    # Run migrations
    run_migrations || { log "ERROR: Migration failed"; rollback_on_failure; }
    
    # Copy files
    copy_files
    
    # Start service
    start_service
    
    # Verify deployment
    if verify_deployment; then
        log "=================================================="
        log "Deployment completed successfully!"
        log "=================================================="
    else
        rollback_on_failure
    fi
}

# Execute main function
main
