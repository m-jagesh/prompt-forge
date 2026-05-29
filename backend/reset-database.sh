#!/bin/bash
# Script to reset the database and apply all migrations

set -e

echo "🔄 Resetting database..."

cd "$(dirname "$0")/PromptVault.Api"

# Check if backend is running
if lsof -i :5118 &> /dev/null 2>&1; then
    echo "❌ Backend is still running on port 5118"
    echo "Please stop the backend first (Ctrl+C in the dotnet terminal)"
    exit 1
fi

# Backup existing database if it exists
if [ -f "promptvault.db" ]; then
    echo "📦 Backing up existing database..."
    cp promptvault.db "promptvault.db.backup.$(date +%Y%m%d_%H%M%S)"
    
    # Delete the old database
    echo "🗑️  Deleting old database..."
    rm promptvault.db promptvault.db-shm promptvault.db-wal 2>/dev/null || true
fi

# Apply all migrations
echo "🚀 Applying all migrations..."
dotnet ef database update --context PromptVaultDbContext

echo "✅ Database reset complete!"
echo ""
echo "You can now start the backend with: cd PromptVault.Api && dotnet run"
