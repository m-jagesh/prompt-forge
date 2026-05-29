import { FlagButton, ModerationHistoryBadge } from '@features/moderation/components';
import { RatingDisplay } from '@features/prompts/components/RatingDisplay';
import { usePromptTypesConfig } from '@shared/hooks/useMetadataConfig';
import { Clock, Copy, Eye, MessageSquare } from '@shared/icons';
import { getMetadataDisplay } from '@shared/lib/metadataDisplay';
import { formatCompactNumber, parseUtcDate } from '@shared/lib/utils';
import type { PromptWithComments } from '@shared/types';
import { Badge } from '@shared/ui/badge';
import { Card } from '@shared/ui/card';
import { Tooltip, TooltipContent, TooltipProvider, TooltipTrigger } from '@shared/ui/tooltip';
import { formatDistanceToNow } from 'date-fns';
import { Link } from 'react-router-dom';

interface PromptCardProps {
  prompt: PromptWithComments;
  showAuthorBadge?: boolean;
}

export const PromptCard = ({ prompt, showAuthorBadge = false }: PromptCardProps) => {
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

  // Get dynamic prompt types for archived detection
  const { data: promptTypes } = usePromptTypesConfig();

  // Check if prompt type is archived
  const promptTypeDisplay = promptType ? getMetadataDisplay(promptType, promptTypes || []) : null;

  return (
    <Link to={`/prompt/${id}`}>
      <Card className="p-5 hover:border-primary/30 hover:bg-muted/20 transition-all duration-200 cursor-pointer border-border bg-card">
        <div className="flex gap-4">
          {/* Content section */}
          <div className="flex-1 space-y-3">
            <div>
              <div className="flex items-center gap-2 mb-2">
                <h3 className="text-xl font-semibold text-foreground hover:text-primary transition-colors flex-1">
                  {title}
                </h3>
                {/* Moderation History Badge - Compact variant for cards */}
                {(prompt as any).moderatedAt && (
                  <ModerationHistoryBadge
                    isHidden={(prompt as any).isHidden || false}
                    moderatedAt={(prompt as any).moderatedAt}
                    moderationReason={(prompt as any).moderationReason}
                    moderatorName={(prompt as any).moderatedByUserId}
                    contentType="prompt"
                    variant="compact"
                  />
                )}
              </div>
              <p className="text-muted-foreground line-clamp-2">{description}</p>
            </div>

            {/* Prompt Type Badge */}
            {promptTypeDisplay && (
              <div>
                <TooltipProvider>
                  <Tooltip>
                    <TooltipTrigger asChild>
                      <Badge
                        variant="secondary"
                        className={
                          promptTypeDisplay.isArchived
                            ? 'gap-1 bg-muted text-muted-foreground border-muted'
                            : 'gap-1 bg-orange-100 dark:bg-orange-900/30 text-orange-800 dark:text-orange-200 border-orange-200 dark:border-orange-800'
                        }
                      >
                        {promptTypeDisplay.icon && <span>{promptTypeDisplay.icon}</span>}
                        <span>{promptTypeDisplay.display}</span>
                      </Badge>
                    </TooltipTrigger>
                    {promptTypeDisplay.isArchived && (
                      <TooltipContent>
                        <p className="text-xs">
                          This prompt type is no longer active but was used when this prompt was
                          created.
                        </p>
                      </TooltipContent>
                    )}
                  </Tooltip>
                </TooltipProvider>
              </div>
            )}

            {/* Tags */}
            {tags && tags.length > 0 && (
              <div className="flex flex-wrap gap-2">
                {tags.map((tag, index) => (
                  <Badge key={index} variant="secondary" className="text-xs">
                    {tag}
                  </Badge>
                ))}
              </div>
            )}

            {/* Rating display */}
            <RatingDisplay
              averageRating={averageRating}
              ratingCount={ratingCount}
              size="sm"
              showCount
            />

            {/* Meta info */}
            <div className="flex flex-wrap items-center gap-x-4 gap-y-2 text-sm text-muted-foreground">
              <div className="flex items-center gap-1">
                <MessageSquare className="w-4 h-4" />
                <span>{formatCompactNumber(commentCount)}</span>
              </div>
              <div className="flex items-center gap-1">
                <Eye className="w-4 h-4" />
                <span>{formatCompactNumber(viewCount ?? 0)}</span>
              </div>
              <div className="flex items-center gap-1">
                <Copy className="w-4 h-4" />
                <span>{formatCompactNumber(copyCount)}</span>
              </div>
              <div className="flex items-center gap-1">
                <Clock className="w-4 h-4" />
                <span className="whitespace-nowrap">
                  {formatDistanceToNow(parseUtcDate(createdAt), { addSuffix: true })}
                </span>
              </div>
              <div onClick={(e) => e.preventDefault()}>
                <FlagButton contentId={id} contentType="prompt" />
              </div>
            </div>
          </div>
        </div>
      </Card>
    </Link>
  );
};
