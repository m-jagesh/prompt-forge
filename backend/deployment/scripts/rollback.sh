#!/bin/bash
set -euo pipefail

# PromptVault Rollback Script
# This script restores the previous deployment from backup

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
DEPLOY_DIR="/opt/promptvault"
SERVICE_NAME="promptvault-api"
BACKUP_DIR="/opt/promptvault/backups"

echo "=================================================="
echo "PromptVault API Rollback"
echo "=================================================="
echo "Deploy Directory: $DEPLOY_DIR"
echo "Backup Directory: $BACKUP_DIR"
echo "=================================================="

# Function to log messages
log() {
    echo "[$(date +'%Y-%m-%d %H:%M:%S')] $1"
}

# Function to find latest backup
find_latest_backup() {
    if [ ! -d "$BACKUP_DIR" ]; then
        log "ERROR: Backup directory not found at $BACKUP_DIR"
        exit 1
    fi
    
    LATEST_BACKUP=$(ls -t "$BACKUP_DIR" | head -n1)
    
    if [ -z "$LATEST_BACKUP" ]; then
        log "ERROR: No backups found in $BACKUP_DIR"
        exit 1
    fi
    
    echo "$BACKUP_DIR/$LATEST_BACKUP"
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

# Function to restore backup
restore_backup() {
    BACKUP_PATH=$1
    log "Restoring backup from $BACKUP_PATH..."
    
    # Remove current deployment
    if [ -d "$DEPLOY_DIR/backend" ]; then
        sudo rm -rf "$DEPLOY_DIR/backend"
        log "Removed current deployment"
    fi
    
    # Restore from backup
    sudo cp -r "$BACKUP_PATH" "$DEPLOY_DIR/backend"
    sudo chown -R promptvault:promptvault "$DEPLOY_DIR/backend"
    log "Backup restored successfully"
}

# Function to start service
start_service() {
    log "Starting $SERVICE_NAME service..."
    sudo systemctl start "$SERVICE_NAME"
    log "Service started"
}

# Function to verify rollback
verify_rollback() {
    log "Verifying rollback..."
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
            log "WARNING: Health check failed (HTTP $HTTP_CODE)"
            log "Service may need manual intervention"
            return 1
        fi
    else
        log "ERROR: Service failed to start after rollback"
        return 1
    fi
}

# Main rollback function
main() {
    log "Starting rollback process..."
    
    # Check if running as root or with sudo
    if [ "$EUID" -ne 0 ] && ! sudo -n true 2>/dev/null; then
        log "ERROR: This script requires sudo privileges"
        exit 1
    fi
    
    # Find latest backup
    BACKUP_PATH=$(find_latest_backup)
    log "Using backup: $BACKUP_PATH"
    
    # Stop service
    stop_service
    
    # Restore backup
    restore_backup "$BACKUP_PATH"
    
    # Start service
    start_service
    
    # Verify rollback
    if verify_rollback; then
        log "=================================================="
        log "Rollback completed successfully!"
        log "=================================================="
    else
        log "=================================================="
        log "Rollback completed with warnings"
        log "Please check service logs: journalctl -u $SERVICE_NAME -n 50"
        log "=================================================="
    fi
}

# Execute main function
main
