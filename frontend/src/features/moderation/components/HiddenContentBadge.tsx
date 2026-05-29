import { AlertTriangle, HelpCircle } from '@shared/icons';
import { Link } from 'react-router-dom';

interface HiddenContentBadgeProps {
  reason?: string;
  showHelpText?: boolean;
}

/**
 * Badge shown to content authors when their content has been hidden by moderation
 * Only visible to the content author (not to other users)
 */
export function HiddenContentBadge({ reason, showHelpText = true }: HiddenContentBadgeProps) {
  return (
    <div className="border border-red-300 bg-red-50 rounded-lg p-4 mb-4">
      <div className="flex items-start gap-3">
        <AlertTriangle className="h-5 w-5 text-red-600 mt-0.5 flex-shrink-0" />
        <div className="flex-1">
          <h3 className="text-sm font-semibold text-red-900 mb-1">Content Hidden</h3>
          <p className="text-sm text-red-800 mb-2">
            This content has been hidden by our moderation team
            {reason && (
              <>
                {' '}
                for: <span className="font-medium">{reason}</span>
              </>
            )}
            .
          </p>
          {showHelpText && (
            <div className="flex items-start gap-2 text-sm text-red-700 mt-3 pt-3 border-t border-red-200">
              <HelpCircle className="h-4 w-4 mt-0.5 flex-shrink-0" />
              <div>
                <p className="font-medium mb-1">Why was this hidden?</p>
                <p className="text-red-600 mb-2">
                  Content may be hidden if it violates our community guidelines, including spam,
                  offensive language, copyright infringement, or misleading information.
                </p>
                <div className="flex gap-3 text-sm">
                  <Link
                    to="/guidelines"
                    className="text-red-700 hover:text-red-900 underline font-medium"
                  >
                    View Community Guidelines
                  </Link>
                  <Link
                    to="/support/appeal"
                    className="text-red-700 hover:text-red-900 underline font-medium"
                  >
                    Appeal This Decision
                  </Link>
                </div>
              </div>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
