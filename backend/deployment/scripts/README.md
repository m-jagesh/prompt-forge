# PromptVault Deployment Scripts

This directory contains automated deployment scripts for the PromptVault API to a self-hosted Linux VPS.

## Prerequisites

1. **Linux VPS** with Ubuntu 20.04+ or similar
2. **.NET 8 SDK** installed (`sudo apt install dotnet-sdk-8.0`)
3. **PostgreSQL** database configured
4. **Systemd service** configured (see below)
5. **Nginx** for reverse proxy (optional but recommended)
6. **User account** `promptvault` created: `sudo useradd -r -s /bin/false promptvault`

## Scripts

### deploy.sh

Main deployment script that orchestrates the entire deployment process.

**What it does:**
1. Creates backup of current deployment
2. Builds the application in Release mode
3. Stops the systemd service
4. Runs database migrations
5. Copies new files to deployment directory
6. Starts the systemd service
7. Runs health check verification
8. Rolls back on failure

**Usage:**
```bash
cd /path/to/prompt-forge-devs/backend/deployment/scripts
chmod +x deploy.sh
sudo ./deploy.sh
```

### migrate.sh

Database migration script using EF Core migrations.

**What it does:**
1. Checks for EF Core tools installation
2. Runs `dotnet ef database update` against production database
3. Applies all pending migrations

**Usage:**
```bash
cd /path/to/prompt-forge-devs/backend/deployment/scripts
chmod +x migrate.sh
./migrate.sh
```

**Note:** This script is automatically called by `deploy.sh`, but can be run independently for manual migrations.

### rollback.sh

Emergency rollback script to restore previous deployment.

**What it does:**
1. Finds the latest backup in `/opt/promptvault/backups`
2. Stops the systemd service
3. Restores files from backup
4. Starts the systemd service
5. Runs health check verification

**Usage:**
```bash
cd /path/to/prompt-forge-devs/backend/deployment/scripts
chmod +x rollback.sh
sudo ./rollback.sh
```

## Systemd Service Configuration

Create `/etc/systemd/system/promptvault-api.service`:

```ini
[Unit]
Description=PromptVault API
After=network.target postgresql.service

[Service]
Type=notify
WorkingDirectory=/opt/promptvault/backend/PromptVault.Api
ExecStart=/usr/bin/dotnet /opt/promptvault/backend/PromptVault.Api/bin/Release/net8.0/PromptVault.Api.dll
Restart=always
RestartSec=10
User=promptvault
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=DOTNET_PRINT_TELEMETRY_MESSAGE=false
Environment=ASPNETCORE_URLS=http://localhost:5000

[Install]
WantedBy=multi-user.target
```

Enable and start the service:
```bash
sudo systemctl daemon-reload
sudo systemctl enable promptvault-api
sudo systemctl start promptvault-api
```

## Nginx Configuration (Optional)

Create `/etc/nginx/sites-available/promptvault-api`:

```nginx
server {
    listen 443 ssl http2;
    server_name api.promptvault.example.com;

    ssl_certificate /etc/letsencrypt/live/api.promptvault.example.com/fullchain.pem;
    ssl_certificate_key /etc/letsencrypt/live/api.promptvault.example.com/privkey.pem;

    # Security headers
    add_header X-Frame-Options "SAMEORIGIN" always;
    add_header X-Content-Type-Options "nosniff" always;
    add_header X-XSS-Protection "1; mode=block" always;

    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_cache_bypass $http_upgrade;
        proxy_buffering off;
        client_max_body_size 10M;
    }

    # Prometheus metrics endpoint (restrict to internal network)
    location /metrics {
        proxy_pass http://localhost:5000/metrics;
        allow 10.0.0.0/8;
        deny all;
    }
}

# HTTP to HTTPS redirect
server {
    listen 80;
    server_name api.promptvault.example.com;
    return 301 https://$server_name$request_uri;
}
```

Enable the site:
```bash
sudo ln -s /etc/nginx/sites-available/promptvault-api /etc/nginx/sites-enabled/
sudo nginx -t
sudo systemctl reload nginx
```

## Environment Variables

Set production environment variables in `/opt/promptvault/backend/PromptVault.Api/appsettings.Production.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=promptvault_prod;Username=promptvault_user;Password=YOUR_SECURE_PASSWORD"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    },
    "Serilog": {
      "WriteTo": [
        {
          "Name": "File",
          "Args": {
            "path": "/var/log/promptvault/api/log-.json",
            "rollingInterval": "Day",
            "retainedFileCountLimit": 30,
            "formatter": "Serilog.Formatting.Json.JsonFormatter, Serilog"
          }
        }
      ]
    }
  },
  "AllowedHosts": "*",
  "Cors": {
    "AllowedOrigins": [
      "https://promptvault.example.com"
    ]
  }
}
```

Create log directory:
```bash
sudo mkdir -p /var/log/promptvault/api
sudo chown promptvault:promptvault /var/log/promptvault/api
```

## Deployment Checklist

- [ ] .NET 8 SDK installed
- [ ] PostgreSQL database created
- [ ] Database connection string configured
- [ ] `promptvault` user created
- [ ] Systemd service file created and enabled
- [ ] Nginx configured (if using)
- [ ] SSL certificate obtained (Let's Encrypt)
- [ ] Log directory created with proper permissions
- [ ] Firewall configured (ports 80, 443, 5432)
- [ ] Backup directory `/opt/promptvault/backups` exists

## Monitoring

**Check service status:**
```bash
sudo systemctl status promptvault-api
```

**View logs:**
```bash
sudo journalctl -u promptvault-api -f
```

**View application logs:**
```bash
sudo tail -f /var/log/promptvault/api/log-$(date +%Y%m%d).json | jq
```

**Health check:**
```bash
curl http://localhost:5000/api/v1/health
```

**Metrics:**
```bash
curl http://localhost:5000/metrics
```

## Troubleshooting

**Service won't start:**
- Check logs: `sudo journalctl -u promptvault-api -n 50`
- Verify database connection string
- Check file permissions: `ls -la /opt/promptvault/backend`

**Migration fails:**
- Check database connectivity
- Verify EF Core tools installed: `dotnet ef --version`
- Run migration manually with verbose output: `./migrate.sh`

**Health check fails:**
- Verify service is running: `systemctl is-active promptvault-api`
- Check if port 5000 is listening: `sudo netstat -tlnp | grep 5000`
- Review application logs

## Backup Management

Backups are stored in `/opt/promptvault/backups` with timestamps.

**List backups:**
```bash
ls -lh /opt/promptvault/backups
```

**Manual backup:**
```bash
TIMESTAMP=$(date +'%Y%m%d_%H%M%S')
sudo cp -r /opt/promptvault/backend /opt/promptvault/backups/backup_$TIMESTAMP
```

**Clean old backups (keep last 10):**
```bash
cd /opt/promptvault/backups
ls -t | tail -n +11 | xargs -r rm -rf
```
