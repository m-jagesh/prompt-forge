import { Copy, Eye, MessageSquare, Star } from '@shared/icons';
import { PROMPT_TYPE_ICONS } from '@shared/lib/constants';
import { formatCompactNumber, parseUtcDate } from '@shared/lib/utils';
import type { PromptWithComments } from '@shared/types';
import { Badge } from '@shared/ui/badge';
import { formatDistanceToNow } from 'date-fns';
import { Link } from 'react-router-dom';

interface PromptListItemProps {
  prompt: PromptWithComments;
  hideStats?: boolean;
}

export const PromptListItem = ({ prompt, hideStats = false }: PromptListItemProps) => {
  const {
    id,
    title,
    description,
    promptType,
    useCaseTags: tags,
    commentCount = 0,
    viewCount,
    copyCount = 0,
    createdAt,
    averageRating,
    ratingCount,
  } = prompt;

  return (
    <Link
      to={`/prompt/${id}`}
      className="block py-6 px-6 hover:bg-muted/20 hover:shadow-md transition-all group rounded-sm"
    >
      {/* Top line: rating + type + time */}
      <div className="flex items-center gap-4 text-sm mb-2">
        {/* Rating */}
        {averageRating && ratingCount > 0 && (
          <div className="flex items-center gap-1 text-muted-foreground">
            <Star className="w-4 h-4 fill-yellow-400 text-yellow-400" />
            <span className="font-medium">{averageRating.toFixed(1)}</span>
            <span className="text-xs text-muted-foreground/60">({ratingCount})</span>
          </div>
        )}

        {/* Type badge */}
        {promptType && (
          <Badge
            variant="secondary"
            className="gap-1 text-xs py-0.5 h-5 bg-orange-100 dark:bg-orange-900/30 text-orange-800 dark:text-orange-200 border-orange-200 dark:border-orange-800"
          >
            <span>{PROMPT_TYPE_ICONS[promptType]}</span>
            <span>{promptType}</span>
          </Badge>
        )}

        {/* Time - right aligned */}
        <div className="ml-auto text-xs text-muted-foreground/60">
          {formatDistanceToNow(parseUtcDate(createdAt), { addSuffix: true })}
        </div>
      </div>

      {/* Title - prominent */}
      <h3 className="text-xl font-semibold mb-1.5 text-foreground group-hover:text-primary transition-colors">
        {title}
      </h3>

      {/* Description - subtle, two lines */}
      <p className="text-sm text-muted-foreground line-clamp-2 mb-3">{description}</p>

      {/* Bottom line: tags + stats */}
      <div className="flex items-center gap-4 text-xs">
        {/* Tags */}
        {tags && tags.length > 0 && (
          <div className="flex gap-2 flex-wrap">
            {tags.slice(0, 4).map((tag, index) => (
              <span key={index} className="text-muted-foreground/70">
                #{tag}
              </span>
            ))}
            {tags.length > 4 && (
              <span className="text-muted-foreground/50">+{tags.length - 4}</span>
            )}
          </div>
        )}

        {/* Stats - right aligned */}
        {!hideStats && (
          <div className="ml-auto flex items-center gap-3 text-muted-foreground">
            <span className="flex items-center gap-1">
              <Eye className="w-3.5 h-3.5" />
              {formatCompactNumber(viewCount ?? 0)}
            </span>
            <span className="flex items-center gap-1">
              <MessageSquare className="w-3.5 h-3.5" />
              {formatCompactNumber(commentCount)}
            </span>
            <span className="flex items-center gap-1">
              <Copy className="w-3.5 h-3.5" />
              {formatCompactNumber(copyCount)}
            </span>
          </div>
        )}
      </div>
    </Link>
  );
};
