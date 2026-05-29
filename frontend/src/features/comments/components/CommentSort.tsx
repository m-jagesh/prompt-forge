import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@shared/ui/select';
import { ArrowDownUp, MessageCircle, Sparkles, TrendingUp, User } from '@shared/icons';

interface CommentSortProps {
  value: string;
  onValueChange: (value: string) => void;
}

/**
 * Sort option configuration with icons and descriptions
 */
const SORT_OPTIONS = [
  { value: 'newest', label: 'Newest', icon: ArrowDownUp, description: 'Most recent first' },
  { value: 'oldest', label: 'Oldest', icon: ArrowDownUp, description: 'Oldest first' },
  { value: 'score', label: 'Top', icon: TrendingUp, description: 'Highest voted' },
  {
    value: 'most-helpful',
    label: 'Most Helpful',
    icon: Sparkles,
    description: 'Most helpful reactions',
  },
  {
    value: 'controversial',
    label: 'Controversial',
    icon: MessageCircle,
    description: 'Most engagement',
  },
  { value: 'user-first', label: 'My Comments', icon: User, description: 'Your comments first' },
] as const;

export function CommentSort({ value, onValueChange }: CommentSortProps) {
  return (
    <div className="flex items-center gap-2">
      <label htmlFor="comment-sort" className="text-sm font-medium text-muted-foreground">
        Sort by:
      </label>
      <Select value={value} onValueChange={onValueChange}>
        <SelectTrigger id="comment-sort" className="w-[160px]" aria-label="Sort comments by">
          <SelectValue placeholder="Sort by..." />
        </SelectTrigger>
        <SelectContent>
          {SORT_OPTIONS.map((option) => {
            const Icon = option.icon;
            return (
              <SelectItem key={option.value} value={option.value}>
                <div className="flex items-center gap-2">
                  <Icon className="h-3.5 w-3.5 text-muted-foreground" />
                  <span>{option.label}</span>
                </div>
              </SelectItem>
            );
          })}
        </SelectContent>
      </Select>
    </div>
  );
}
