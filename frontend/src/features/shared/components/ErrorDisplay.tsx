/**
 * ErrorDisplay Component
 *
 * Displays API errors in RFC 7807 ProblemDetails format
 * with user-friendly messages and optional technical details.
 */
import { ApiError, ProblemDetails } from '@features/shared/types';
import { Alert, AlertDescription, AlertTitle } from '@shared/ui/alert';
import { AlertCircle, XCircle } from 'lucide-react';

interface ErrorDisplayProps {
  error: ApiError | ProblemDetails | Error | unknown;
  className?: string;
  showDetails?: boolean;
  onDismiss?: () => void;
}

/**
 * Display error in a user-friendly format
 * Handles ApiError, ProblemDetails, and generic Error objects
 */
export function ErrorDisplay({
  error,
  className = '',
  showDetails = false,
  onDismiss,
}: ErrorDisplayProps) {
  // Parse error into ProblemDetails format
  const problemDetails = parseToProblemDetails(error);

  // Determine error severity based on status code
  const variant = problemDetails.status >= 500 ? 'destructive' : 'default';
  const Icon = variant === 'destructive' ? XCircle : AlertCircle;

  return (
    <Alert variant={variant} className={className}>
      <Icon className="h-4 w-4" />
      <div className="flex-1">
        <AlertTitle className="flex items-center justify-between">
          <span>{problemDetails.title}</span>
          {onDismiss && (
            <button
              onClick={onDismiss}
              className="text-sm hover:underline"
              aria-label="Dismiss error"
            >
              Dismiss
            </button>
          )}
        </AlertTitle>
        {problemDetails.detail && (
          <AlertDescription className="mt-2">{problemDetails.detail}</AlertDescription>
        )}

        {/* Validation errors */}
        {problemDetails.errors && Object.keys(problemDetails.errors).length > 0 && (
          <AlertDescription className="mt-2">
            <ul className="list-disc list-inside space-y-1">
              {Object.entries(problemDetails.errors).map(([field, messages]) => (
                <li key={field}>
                  <strong>{field}:</strong> {messages.join(', ')}
                </li>
              ))}
            </ul>
          </AlertDescription>
        )}

        {/* Technical details (dev mode or showDetails prop) */}
        {showDetails && (import.meta.env.DEV || showDetails) && (
          <AlertDescription className="mt-3 text-xs opacity-70">
            <details>
              <summary className="cursor-pointer hover:underline">Technical Details</summary>
              <div className="mt-2 space-y-1">
                {problemDetails.type && (
                  <div>
                    <strong>Type:</strong> {problemDetails.type}
                  </div>
                )}
                {problemDetails.status && (
                  <div>
                    <strong>Status:</strong> {problemDetails.status}
                  </div>
                )}
                {problemDetails.traceId && (
                  <div>
                    <strong>Trace ID:</strong> {problemDetails.traceId}
                  </div>
                )}
              </div>
            </details>
          </AlertDescription>
        )}
      </div>
    </Alert>
  );
}

/**
 * Parse any error type into ProblemDetails format
 */
function parseToProblemDetails(error: unknown): ProblemDetails {
  // Already ProblemDetails
  if (isProblemDetails(error)) {
    return error;
  }

  // ApiError with problemDetails
  if (error instanceof ApiError) {
    return error.problemDetails;
  }

  // Standard Error
  if (error instanceof Error) {
    return {
      title: 'Error',
      status: 0,
      detail: error.message,
    };
  }

  // Unknown error type
  return {
    title: 'Unknown Error',
    status: 0,
    detail: String(error || 'An unexpected error occurred'),
  };
}

/**
 * Type guard for ProblemDetails
 */
function isProblemDetails(obj: unknown): obj is ProblemDetails {
  return typeof obj === 'object' && obj !== null && 'title' in obj && 'status' in obj;
}

/**
 * Hook to extract error message for inline display
 */
export function useErrorMessage(error: unknown): string {
  const problemDetails = parseToProblemDetails(error);
  return problemDetails.detail || problemDetails.title;
}

/**
 * Inline error text component (for form fields)
 */
interface InlineErrorProps {
  error: unknown;
  className?: string;
}

export function InlineError({ error, className = '' }: InlineErrorProps) {
  const message = useErrorMessage(error);

  return <p className={`text-sm text-red-600 dark:text-red-400 ${className}`}>{message}</p>;
}
