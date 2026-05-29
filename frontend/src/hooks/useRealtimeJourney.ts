import * as settingsApi from '@/core/api/settings';
import { useAuth } from '@/core/contexts/AuthContext';
import { JourneyEvent } from '@/lib/api/journeys';
import { logger } from '@core/utils/logger';
import * as signalR from '@microsoft/signalr';
import { useQuery } from '@tanstack/react-query';
import { useCallback, useEffect, useRef, useState } from 'react';

/**
 * Hook for real-time journey tracking updates via SignalR
 * v1.5: Real-time Dashboard Enhancement (Nov 8, 2025)
 *
 * Features:
 * - Optional WebSocket connection controlled by feature flag
 * - Automatic reconnection with exponential backoff
 * - Admin-only access (requires authentication)
 * - Real-time event streaming from backend
 */
export const useRealtimeJourney = () => {
  const [connection, setConnection] = useState<signalR.HubConnection | null>(null);
  const [isConnected, setIsConnected] = useState(false);
  const [latestEvent, setLatestEvent] = useState<JourneyEvent | null>(null);
  const [eventCount, setEventCount] = useState(0);
  const { accessToken, isAuthenticated } = useAuth();
  const reconnectTimerRef = useRef<NodeJS.Timeout | null>(null);

  // Fetch feature flag to determine if real-time tracking is enabled
  const { data: featureFlag, isLoading: isFlagLoading } = useQuery({
    queryKey: ['feature-flag', 'realtime_journey_tracking'],
    queryFn: () => settingsApi.getFeatureFlag('realtime_journey_tracking'),
    enabled: isAuthenticated, // Only fetch if authenticated
    refetchInterval: 30000, // Refetch every 30 seconds to detect admin changes
    retry: false,
  });

  const isRealtimeEnabled = featureFlag?.isEnabled ?? false;

  // Create connection only if feature is enabled
  useEffect(() => {
    if (!isAuthenticated || !accessToken || !isRealtimeEnabled || isFlagLoading) {
      // Clean up existing connection if feature is disabled
      if (connection) {
        connection.stop();
        setConnection(null);
        setIsConnected(false);
      }
      return;
    }

    const hubUrl = `${import.meta.env.VITE_API_URL?.replace('/api/v2', '') || 'http://localhost:5118'}/hubs/journey`;

    const newConnection = new signalR.HubConnectionBuilder()
      .withUrl(hubUrl, {
        accessTokenFactory: () => accessToken,
        transport:
          signalR.HttpTransportType.WebSockets | signalR.HttpTransportType.ServerSentEvents,
      })
      .withAutomaticReconnect({
        nextRetryDelayInMilliseconds: (retryContext) => {
          // Exponential backoff: 0s, 2s, 10s, 30s, then 60s
          if (retryContext.previousRetryCount === 0) return 0;
          if (retryContext.previousRetryCount === 1) return 2000;
          if (retryContext.previousRetryCount === 2) return 10000;
          if (retryContext.previousRetryCount === 3) return 30000;
          return 60000;
        },
      })
      .configureLogging(signalR.LogLevel.Information)
      .build();

    setConnection(newConnection);

    return () => {
      if (reconnectTimerRef.current) {
        clearTimeout(reconnectTimerRef.current);
      }
      newConnection.stop();
    };
  }, [isAuthenticated, accessToken, isRealtimeEnabled, isFlagLoading]);

  // Start connection and set up event handlers
  useEffect(() => {
    if (!connection) return;

    const startConnection = async () => {
      try {
        await connection.start();
        logger.log('SignalR Connected to JourneyHub');
        setIsConnected(true);
      } catch (err) {
        logger.error('SignalR Connection Error:', err);
        setIsConnected(false);

        // Retry connection after 5 seconds
        reconnectTimerRef.current = setTimeout(() => {
          startConnection();
        }, 5000);
      }
    };

    // Event handlers
    connection.on('ReceiveEvent', (event: JourneyEvent) => {
      setLatestEvent(event);
      setEventCount((prev) => prev + 1);
    });

    connection.onreconnecting(() => {
      logger.log('SignalR Reconnecting...');
      setIsConnected(false);
    });

    connection.onreconnected(() => {
      logger.log('SignalR Reconnected');
      setIsConnected(true);
    });

    connection.onclose(() => {
      logger.log('SignalR Connection Closed');
      setIsConnected(false);
    });

    startConnection();

    return () => {
      connection.off('ReceiveEvent');
    };
  }, [connection]);

  const resetEventCount = useCallback(() => {
    setEventCount(0);
  }, []);

  return {
    isConnected,
    isRealtimeEnabled,
    isFlagLoading,
    latestEvent,
    eventCount,
    resetEventCount,
  };
};
