import type { TopPromptDto } from '@core/api/admin-v2';
import { Copy, Eye, Flame, Star } from '@shared/icons';
import { Link } from 'react-router-dom';

interface MostPopularPromptsProps {
  prompts: TopPromptDto[];
  className?: string;
}

/**
 * MostPopularPrompts Widget
 * Displays most copied/viewed prompts with statistics
 * Modern minimal design without heavy card usage
 */
export function MostPopularPrompts({ prompts, className = '' }: MostPopularPromptsProps) {
  if (!prompts || prompts.length === 0) {
    return (
      <div className={`p-6 bg-muted/10 rounded-lg border border-border/50 ${className}`}>
        <div className="flex items-center gap-3 mb-4">
          <Flame className="h-5 w-5 text-orange-600 dark:text-orange-400" />
          <h3 className="text-lg font-semibold">Most Popular Prompts</h3>
        </div>
        <p className="text-sm text-muted-foreground">No popular prompts in this period</p>
      </div>
    );
  }

  return (
    <div className={`p-6 bg-muted/10 rounded-lg border border-border/50 ${className}`}>
      {/* Header */}
      <div className="flex items-center justify-between mb-4">
        <div className="flex items-center gap-3">
          <Flame className="h-5 w-5 text-orange-600 dark:text-orange-400" />
          <h3 className="text-lg font-semibold">Most Popular Prompts</h3>
        </div>
        <span className="text-xs text-muted-foreground">Top {prompts.length} prompts</span>
      </div>

      {/* Prompts List */}
      <div className="space-y-3">
        {prompts.map((prompt, index) => (
          <Link
            key={prompt.id}
            to={`/prompts/${prompt.id}`}
            className="flex items-start justify-between p-3 bg-background/50 rounded-md border border-border/30 hover:border-primary/40 hover:bg-background/70 transition-all group"
          >
            {/* Left: Rank & Prompt Info */}
            <div className="flex items-start gap-3 flex-1 min-w-0">
              {/* Rank Badge */}
              <div
                className={`flex-shrink-0 w-6 h-6 rounded-full flex items-center justify-center text-xs font-semibold mt-0.5 ${
                  index === 0
                    ? 'bg-yellow-100 text-yellow-700 dark:bg-yellow-900/30 dark:text-yellow-400'
                    : index === 1
                      ? 'bg-gray-100 text-gray-700 dark:bg-gray-800 dark:text-gray-300'
                      : index === 2
                        ? 'bg-orange-100 text-orange-700 dark:bg-orange-900/30 dark:text-orange-400'
                        : 'bg-muted text-muted-foreground'
                }`}
              >
                {index + 1}
              </div>

              {/* Prompt Info */}
              <div className="flex-1 min-w-0">
                <p className="font-medium truncate group-hover:text-primary transition-colors">
                  {prompt.title}
                </p>
                <div className="flex items-center gap-3 text-xs text-muted-foreground mt-1">
                  <span className="flex items-center gap-1">
                    <Copy className="h-3 w-3" />
                    {prompt.copyCount} copies
                  </span>
                  {prompt.viewCount !== undefined && (
                    <>
                      <span>·</span>
                      <span className="flex items-center gap-1">
                        <Eye className="h-3 w-3" />
                        {prompt.viewCount} views
                      </span>
                    </>
                  )}
                  {prompt.averageRating !== undefined && (
                    <>
                      <span>·</span>
                      <span className="flex items-center gap-1">
                        <Star className="h-3 w-3 fill-yellow-400 text-yellow-400" />
                        {prompt.averageRating.toFixed(1)}
                      </span>
                    </>
                  )}
                </div>
                {prompt.author && (
                  <p className="text-xs text-muted-foreground mt-1">by {prompt.author}</p>
                )}
              </div>
            </div>

            {/* Right: Copy Count Badge */}
            <div className="flex items-center gap-2 ml-4">
              <div className="text-right">
                <div className="flex items-center gap-1.5 px-2.5 py-1 rounded-md bg-primary/10 text-primary">
                  <Copy className="h-3.5 w-3.5" />
                  <span className="text-sm font-semibold">{prompt.copyCount}</span>
                </div>
              </div>
            </div>
          </Link>
        ))}
      </div>

      {/* Footer Stats */}
      {prompts.length > 0 && (
        <div className="mt-4 pt-4 border-t border-border/50">
          <div className="grid grid-cols-2 gap-4 text-center">
            <div>
              <p className="text-xs text-muted-foreground">Total Copies</p>
              <p className="text-sm font-semibold mt-1">
                {prompts.reduce((sum, p) => sum + p.copyCount, 0)}
              </p>
            </div>
            <div>
              <p className="text-xs text-muted-foreground">Avg. Copies</p>
              <p className="text-sm font-semibold mt-1">
                {Math.round(prompts.reduce((sum, p) => sum + p.copyCount, 0) / prompts.length)}
              </p>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
