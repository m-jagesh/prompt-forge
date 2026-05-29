import { useRealtimeJourney } from '@/hooks/useRealtimeJourney';
import { JourneyEvent } from '@/lib/api/journeys';
import { Badge } from '@shared/ui/badge';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@shared/ui/card';
import { ScrollArea } from '@shared/ui/scroll-area';
import { Activity, AlertCircle, Radio } from '@shared/icons';
import { useEffect, useRef } from 'react';

/**
 * Real-time Journey Event Feed Component
 * v1.5: Real-time Dashboard Enhancement (Nov 8, 2025)
 *
 * Displays live journey events as they occur via WebSocket connection.
 * Requires admin authentication and feature flag to be enabled.
 */
export function RealtimeEventFeed() {
  const { isConnected, isRealtimeEnabled, isFlagLoading, latestEvent, eventCount } =
    useRealtimeJourney();

  const eventsRef = useRef<JourneyEvent[]>([]);
  const scrollAreaRef = useRef<HTMLDivElement>(null);

  // Add new event to the top of the list
  useEffect(() => {
    if (latestEvent) {
      eventsRef.current = [latestEvent, ...eventsRef.current].slice(0, 50); // Keep last 50 events

      // Auto-scroll to top
      if (scrollAreaRef.current) {
        scrollAreaRef.current.scrollTop = 0;
      }
    }
  }, [latestEvent]);

  const getEventColor = (eventType: string) => {
    const colors: Record<string, string> = {
      page_view: 'bg-blue-500/10 text-blue-700 border-blue-200',
      prompt_view: 'bg-green-500/10 text-green-700 border-green-200',
      prompt_copy: 'bg-purple-500/10 text-purple-700 border-purple-200',
      prompt_vote: 'bg-orange-500/10 text-orange-700 border-orange-200',
      comment_create: 'bg-pink-500/10 text-pink-700 border-pink-200',
      search: 'bg-yellow-500/10 text-yellow-700 border-yellow-200',
      filter_apply: 'bg-indigo-500/10 text-indigo-700 border-indigo-200',
      auth_register: 'bg-emerald-500/10 text-emerald-700 border-emerald-200',
      auth_login: 'bg-teal-500/10 text-teal-700 border-teal-200',
      prompt_create: 'bg-red-500/10 text-red-700 border-red-200',
    };
    return colors[eventType] || 'bg-gray-500/10 text-gray-700 border-gray-200';
  };

  const formatTimestamp = (timestamp: string) => {
    const date = new Date(timestamp);
    return date.toLocaleTimeString('en-US', {
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit',
      hour12: false,
    });
  };

  if (isFlagLoading) {
    return (
      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <Activity className="h-5 w-5" />
            Real-time Event Feed
          </CardTitle>
          <CardDescription>Loading feature status...</CardDescription>
        </CardHeader>
      </Card>
    );
  }

  if (!isRealtimeEnabled) {
    return (
      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <Activity className="h-5 w-5" />
            Real-time Event Feed
          </CardTitle>
          <CardDescription>Real-time tracking is currently disabled</CardDescription>
        </CardHeader>
        <CardContent>
          <div className="flex items-start gap-3 p-4 border border-yellow-200 bg-yellow-50 rounded-lg">
            <AlertCircle className="h-5 w-5 text-yellow-600 mt-0.5" />
            <div>
              <p className="text-sm font-medium text-yellow-900">Feature Disabled</p>
              <p className="text-sm text-yellow-700 mt-1">
                Real-time journey tracking is turned off. Enable it in{' '}
                <a href="/admin/settings" className="underline font-medium">
                  Settings → Features
                </a>{' '}
                to see live events.
              </p>
            </div>
          </div>
        </CardContent>
      </Card>
    );
  }

  return (
    <Card>
      <CardHeader>
        <div className="flex items-center justify-between">
          <div>
            <CardTitle className="flex items-center gap-2">
              <Activity className="h-5 w-5" />
              Real-time Event Feed
            </CardTitle>
            <CardDescription>Live journey events as they happen</CardDescription>
          </div>
          <div className="flex items-center gap-3">
            <Badge variant="outline" className="text-xs">
              {eventCount} events
            </Badge>
            <div className="flex items-center gap-2">
              <Radio
                className={`h-4 w-4 ${isConnected ? 'text-green-600 animate-pulse' : 'text-gray-400'}`}
              />
              <span
                className={`text-xs font-medium ${isConnected ? 'text-green-600' : 'text-gray-400'}`}
              >
                {isConnected ? 'Connected' : 'Disconnected'}
              </span>
            </div>
          </div>
        </div>
      </CardHeader>
      <CardContent>
        {eventsRef.current.length === 0 ? (
          <div className="flex items-center justify-center p-8 text-center text-muted-foreground">
            <div>
              <Activity className="h-12 w-12 mx-auto mb-3 opacity-20" />
              <p className="text-sm font-medium">Waiting for events...</p>
              <p className="text-xs mt-1">
                Live journey events will appear here when users interact with the site
              </p>
            </div>
          </div>
        ) : (
          <ScrollArea className="h-[400px]" ref={scrollAreaRef}>
            <div className="space-y-2">
              {eventsRef.current.map((event, index) => (
                <div
                  key={`${event.timestamp}-${index}`}
                  className="p-3 border rounded-lg hover:bg-muted/50 transition-colors"
                >
                  <div className="flex items-start justify-between gap-3">
                    <div className="flex-1 min-w-0">
                      <div className="flex items-center gap-2 mb-1">
                        <Badge
                          variant="outline"
                          className={`text-xs ${getEventColor(event.eventType)}`}
                        >
                          {event.eventType}
                        </Badge>
                        <span className="text-xs text-muted-foreground">
                          {formatTimestamp(event.timestamp)}
                        </span>
                      </div>
                      {event.pagePath && (
                        <p className="text-sm font-mono text-muted-foreground truncate">
                          {event.pagePath}
                        </p>
                      )}
                      {event.action && (
                        <p className="text-xs text-muted-foreground mt-1">Action: {event.action}</p>
                      )}
                    </div>
                    <div className="text-right text-xs text-muted-foreground flex-shrink-0">
                      {event.userId ? (
                        <Badge variant="secondary" className="text-xs">
                          User: {event.userId.slice(0, 8)}
                        </Badge>
                      ) : (
                        <Badge variant="outline" className="text-xs">
                          Session: {event.sessionId?.slice(0, 8)}
                        </Badge>
                      )}
                    </div>
                  </div>
                </div>
              ))}
            </div>
          </ScrollArea>
        )}
      </CardContent>
    </Card>
  );
}
