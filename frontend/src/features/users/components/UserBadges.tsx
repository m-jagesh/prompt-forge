import * as LucideIcons from '@shared/icons';
import { Award, Trophy } from '@shared/icons';
import { Button } from '@shared/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@shared/ui/card';
import { Dialog, DialogContent, DialogHeader, DialogTitle } from '@shared/ui/dialog';
import { Tooltip, TooltipContent, TooltipProvider, TooltipTrigger } from '@shared/ui/tooltip';
import { formatDistanceToNow } from 'date-fns';
import { KeyboardEvent, useEffect, useRef, useState } from 'react';

interface BadgeData {
  badgeId: string;
  name: string;
  description: string;
  iconName: string;
  category: string;
  points: number;
  awardedAt: string;
  criteria: string;
}

interface UserBadgesProps {
  badges: BadgeData[];
  showAll?: boolean;
  isOwnProfile?: boolean;
  isLoading?: boolean;
  error?: Error | null;
  onRetry?: () => void;
}

/**
 * User badges component - displays achievement badges
 * CS-41240: Badge Display on My Profile Page
 *
 * Features:
 * - Responsive grid (3/4/6 badges per row)
 * - Badge tier gradients (Gold/Silver/Bronze)
 * - Hover tooltips with 300ms delay
 * - Modal with accessibility
 * - Empty state
 * - Keyboard navigation
 */
export function UserBadges({
  badges,
  showAll = true,
  isOwnProfile = false,
  isLoading = false,
  error = null,
  onRetry,
}: UserBadgesProps) {
  const [selectedBadge, setSelectedBadge] = useState<BadgeData | null>(null);
  const [retryCount, setRetryCount] = useState(0);
  const [isRetrying, setIsRetrying] = useState(false);
  const [retryTimer, setRetryTimer] = useState<NodeJS.Timeout | null>(null);

  // Auto-retry logic (AC-15): 10s interval, max 10 attempts
  useEffect(() => {
    if (error && onRetry && retryCount < 10 && !isRetrying) {
      setIsRetrying(true);
      const timer = setTimeout(() => {
        setRetryCount((prev) => prev + 1);
        onRetry();
      }, 10000); // 10 second interval
      setRetryTimer(timer);

      return () => {
        clearTimeout(timer);
      };
    } else if (!error && (isRetrying || retryCount > 0)) {
      // Reset retry state on success
      setRetryCount(0);
      setIsRetrying(false);
      if (retryTimer) {
        clearTimeout(retryTimer);
        setRetryTimer(null);
      }
    }
  }, [error, onRetry, retryCount, isRetrying]);

  // Handle manual cancel of auto-retry
  const handleCancelRetry = () => {
    if (retryTimer) {
      clearTimeout(retryTimer);
      setRetryTimer(null);
    }
    setIsRetrying(false);
    setRetryCount(10); // Prevent further auto-retries
  };

  // Handle manual retry button click
  const handleManualRetry = () => {
    if (onRetry) {
      setRetryCount(0);
      setIsRetrying(false);
      onRetry();
    }
  };

  // Loading state - Show skeleton while fetching data
  if (isLoading) {
    return <LoadingSkeleton />;
  }

  // Empty state (AC-1) - Only show when NOT loading and no badges
  if (badges.length === 0 && isOwnProfile && !error) {
    return <EmptyState />;
  }

  // Error state (AC-14) - Only show if there's an actual error
  if (error && isOwnProfile) {
    return (
      <Card className="overflow-hidden border-2 border-destructive/20">
        <CardHeader className="bg-gradient-to-r from-red-50 to-orange-50 dark:from-red-950/20 dark:to-orange-950/20">
          <CardTitle className="flex items-center gap-3">
            <div className="p-2 bg-gradient-to-br from-red-500 to-orange-500 rounded-lg">
              <Award className="h-5 w-5 text-white" />
            </div>
            <span className="text-xl font-bold">Achievement Badges</span>
          </CardTitle>
        </CardHeader>
        <CardContent className="pt-6">
          <div className="flex flex-col items-center justify-center py-12 text-center space-y-4">
            <div className="p-4 bg-destructive/10 rounded-full">
              <Trophy className="h-12 w-12 text-destructive" />
            </div>
            <div>
              <p className="text-lg font-semibold text-destructive mb-1">Unable to Load Badges</p>
              <p className="text-sm text-muted-foreground max-w-sm">
                {isRetrying
                  ? `Retrying automatically in 10 seconds... (Attempt ${retryCount + 1}/10)`
                  : 'Failed to load badges. Please try again.'}
              </p>
            </div>
            <div className="flex gap-2">
              {isRetrying ? (
                <Button variant="outline" size="sm" onClick={handleCancelRetry}>
                  Cancel Auto-Retry
                </Button>
              ) : (
                <Button variant="default" size="sm" onClick={handleManualRetry}>
                  Retry Now
                </Button>
              )}
            </div>
          </div>
        </CardContent>
      </Card>
    );
  }

  // Sort badges: points DESC, awardedAt DESC, name ASC (AC-4)
  const sortedBadges = [...badges].sort((a, b) => {
    // Primary: points DESC
    if (b.points !== a.points) {
      return b.points - a.points;
    }
    // Secondary: awardedAt DESC (more recent first)
    const dateA = new Date(a.awardedAt).getTime();
    const dateB = new Date(b.awardedAt).getTime();
    if (dateB !== dateA) {
      return dateB - dateA;
    }
    // Tertiary: name ASC (alphabetical)
    return a.name.localeCompare(b.name);
  });

  return (
    <TooltipProvider delayDuration={300}>
      <div>
        {/* Header Section */}
        <div className="mb-6">
          <div className="flex items-center justify-between">
            <div className="flex items-center gap-3">
              <div className="p-2 bg-gradient-to-br from-purple-500 to-blue-500 rounded-lg shadow-lg">
                <Award className="h-6 w-6 text-white" />
              </div>
              <div>
                <h2 className="text-2xl font-bold">Achievement Badges</h2>
                <p className="text-sm text-muted-foreground mt-1">
                  {badges.length} {badges.length === 1 ? 'badge' : 'badges'} earned •{' '}
                  {badges.reduce((sum, b) => sum + b.points, 0)} points total
                </p>
              </div>
            </div>
          </div>
        </div>

        {/* Badges Grid */}
        <div className="grid grid-cols-3 sm:grid-cols-4 lg:grid-cols-6 gap-4">
          {sortedBadges.map((badge) => (
            <BadgeCard key={badge.badgeId} badge={badge} onClick={() => setSelectedBadge(badge)} />
          ))}
        </div>
      </div>

      {/* Badge Detail Modal (AC-6, AC-7, AC-16) */}
      <BadgeModal
        badge={selectedBadge}
        open={selectedBadge !== null}
        onClose={() => setSelectedBadge(null)}
      />
    </TooltipProvider>
  );
}

/**
 * Empty state component (AC-1)
 */
function EmptyState() {
  return (
    <Card className="overflow-hidden border-2">
      <CardHeader className="bg-gradient-to-r from-gray-50 to-slate-50 dark:from-gray-950/20 dark:to-slate-950/20">
        <CardTitle className="flex items-center gap-3">
          <div className="p-2 bg-gradient-to-br from-gray-400 to-slate-400 rounded-lg">
            <Award className="h-5 w-5 text-white" />
          </div>
          <div>
            <span className="text-xl font-bold">Achievement Badges</span>
            <p className="text-sm font-normal text-muted-foreground mt-1">0 badges earned</p>
          </div>
        </CardTitle>
      </CardHeader>
      <CardContent className="pt-8">
        <div className="flex flex-col items-center justify-center py-12 text-center">
          <div className="relative mb-6">
            <div className="absolute inset-0 bg-gradient-to-r from-purple-200 to-blue-200 dark:from-purple-800 dark:to-blue-800 rounded-full blur-2xl opacity-30" />
            <Trophy className="h-20 w-20 text-gray-400 relative" style={{ color: '#9CA3AF' }} />
          </div>
          <h3 className="text-xl font-semibold mb-2">Start Your Badge Collection!</h3>
          <p className="text-sm text-muted-foreground mb-6 max-w-md">
            Earn badges by being active on PromptVault. Each badge represents your achievements and
            contributions.
          </p>
          <div className="grid grid-cols-1 sm:grid-cols-3 gap-4 w-full max-w-2xl">
            <div className="p-4 bg-gradient-to-br from-purple-50 to-purple-100 dark:from-purple-950/30 dark:to-purple-900/30 rounded-lg border">
              <div className="text-2xl mb-2">✨</div>
              <p className="font-medium text-sm">Create Prompts</p>
              <p className="text-xs text-muted-foreground mt-1">Share quality prompts</p>
            </div>
            <div className="p-4 bg-gradient-to-br from-blue-50 to-blue-100 dark:from-blue-950/30 dark:to-blue-900/30 rounded-lg border">
              <div className="text-2xl mb-2">💬</div>
              <p className="font-medium text-sm">Engage Community</p>
              <p className="text-xs text-muted-foreground mt-1">Comment and discuss</p>
            </div>
            <div className="p-4 bg-gradient-to-br from-green-50 to-green-100 dark:from-green-950/30 dark:to-green-900/30 rounded-lg border">
              <div className="text-2xl mb-2">🏆</div>
              <p className="font-medium text-sm">Build Reputation</p>
              <p className="text-xs text-muted-foreground mt-1">Help others succeed</p>
            </div>
          </div>
        </div>
      </CardContent>
    </Card>
  );
}

/**
 * Badge card component with tier gradients and tooltips
 */
interface BadgeCardProps {
  badge: BadgeData;
  onClick: () => void;
}

function BadgeCard({ badge, onClick }: BadgeCardProps) {
  const [tooltipOpen, setTooltipOpen] = useState(false);
  const cardRef = useRef<HTMLButtonElement>(null);

  // Get badge tier gradient based on points (AC-18)
  const getTierGradient = (points: number): string => {
    if (points >= 150) {
      // Gold - Glowing golden gradient
      return 'bg-gradient-to-br from-yellow-300 via-yellow-400 to-amber-500 shadow-[0_0_30px_rgba(251,191,36,0.6)] hover:shadow-[0_0_50px_rgba(251,191,36,0.8)]';
    } else if (points >= 50) {
      // Silver - Glowing silver gradient
      return 'bg-gradient-to-br from-gray-200 via-slate-300 to-gray-400 shadow-[0_0_30px_rgba(203,213,225,0.6)] hover:shadow-[0_0_50px_rgba(203,213,225,0.8)]';
    } else {
      // Bronze
      return 'bg-gradient-to-br from-orange-400 via-amber-600 to-orange-700 shadow-[0_0_30px_rgba(251,146,60,0.5)] hover:shadow-[0_0_50px_rgba(251,146,60,0.7)]';
    }
  };

  // Get icon component from Lucide (AC-11: Trophy fallback)
  const getIcon = () => {
    // Null safety check for iconName
    if (!badge.iconName) {
      return <Trophy className="h-5 w-5" />;
    }

    const iconName = badge.iconName
      .split('-')
      .map((word) => word.charAt(0).toUpperCase() + word.slice(1))
      .join('');

    const IconComponent = (LucideIcons as any)[iconName];
    if (IconComponent) {
      return <IconComponent className="h-5 w-5" />;
    }
    return <Trophy className="h-5 w-5" />;
  };

  // Truncate badge name >15 chars with word boundary awareness (AC-10)
  const truncateName = (name: string): string => {
    if (name.length <= 15) {
      return name;
    }
    // Find last space before 15 chars
    const truncated = name.substring(0, 15);
    const lastSpace = truncated.lastIndexOf(' ');

    if (lastSpace > 8) {
      // Use word boundary if space exists after 8 chars
      return truncated.substring(0, lastSpace) + '...';
    }
    // Fixed 15-char truncation if no good word boundary
    return truncated + '...';
  };

  // Keyboard navigation (AC-21, AC-22)
  const handleKeyDown = (e: KeyboardEvent<HTMLButtonElement>) => {
    if (e.key === 'Enter' || e.key === ' ') {
      e.preventDefault();
      onClick();
    }
  };

  // Format relative date for aria-label (AC-12)
  const getRelativeDate = (): string => {
    return formatDistanceToNow(new Date(badge.awardedAt), { addSuffix: true });
  };

  const tierGradient = getTierGradient(badge.points);

  return (
    <Tooltip open={tooltipOpen} onOpenChange={setTooltipOpen}>
      <TooltipTrigger asChild>
        <button
          ref={cardRef}
          onClick={onClick}
          onKeyDown={handleKeyDown}
          onMouseEnter={() => setTooltipOpen(true)}
          onMouseLeave={() => setTooltipOpen(false)}
          onFocus={() => setTooltipOpen(true)}
          onBlur={() => setTooltipOpen(false)}
          className={`
            relative flex flex-col items-center justify-center p-3 rounded-xl
            ${tierGradient}
            transition-all duration-300 ease-in-out
            hover:scale-110 focus:scale-110
            hover:-translate-y-1 focus:-translate-y-1
            shadow-lg hover:shadow-2xl focus:shadow-2xl
            focus:outline-none focus:ring-2 focus:ring-primary focus:ring-offset-2
            text-white
            w-full aspect-square
            sm:w-auto sm:h-[120px]
            h-[100px]
            cursor-pointer
            group
            overflow-hidden
          `}
          aria-label={`${badge.name} badge, ${badge.points} points, earned ${getRelativeDate()}`}
          aria-describedby={`tooltip-${badge.badgeId}`}
        >
          {/* Shine effect overlay */}
          <div className="absolute inset-0 bg-gradient-to-tr from-transparent via-white/20 to-transparent opacity-0 group-hover:opacity-100 transition-opacity duration-300" />

          {/* Glow effect behind icon */}
          <div className="absolute top-1/2 left-1/2 -translate-x-1/2 -translate-y-1/2 w-20 h-20 bg-white/30 rounded-full blur-xl opacity-50 group-hover:opacity-100 transition-opacity duration-300" />

          {/* Icon with animation and enhanced styling */}
          <div className="transform transition-all duration-300 group-hover:scale-150 group-hover:rotate-12 relative z-10">
            <div className="p-4 bg-white/20 backdrop-blur-sm rounded-full border-2 border-white/30 shadow-2xl group-hover:border-white/50 transition-all duration-300">
              <div className="text-white drop-shadow-[0_2px_8px_rgba(0,0,0,0.3)]">{getIcon()}</div>
            </div>
          </div>

          {/* Points badge at bottom */}
          <span className="absolute bottom-2 left-1/2 -translate-x-1/2 text-xs font-bold relative z-10 drop-shadow-md bg-black/30 px-3 py-1 rounded-full backdrop-blur-sm border border-white/20">
            {badge.points}pts
          </span>
        </button>
      </TooltipTrigger>
      <TooltipContent id={`tooltip-${badge.badgeId}`} className="max-w-xs">
        <div className="space-y-1">
          <p className="text-sm font-semibold">{badge.name}</p>
          <p className="text-xs text-muted-foreground">{badge.description}</p>
          <p className="text-xs text-primary font-medium">Click to see full details</p>
        </div>
      </TooltipContent>
    </Tooltip>
  );
}

/**
 * Badge detail modal with accessibility (AC-6, AC-7, AC-16)
 */
interface BadgeModalProps {
  badge: BadgeData | null;
  open: boolean;
  onClose: () => void;
}

function BadgeModal({ badge, open, onClose }: BadgeModalProps) {
  const closeButtonRef = useRef<HTMLButtonElement>(null);

  // Set initial focus on close button when modal opens (AC-16)
  useEffect(() => {
    if (open && closeButtonRef.current) {
      setTimeout(() => closeButtonRef.current?.focus(), 100);
    }
  }, [open]);

  // Keyboard navigation: Escape key closes modal (AC-7)
  useEffect(() => {
    const handleKeyDown = (e: globalThis.KeyboardEvent) => {
      if (e.key === 'Escape' && open) {
        onClose();
      }
    };

    if (open) {
      document.addEventListener('keydown', handleKeyDown);
      // Lock body scroll (AC-16)
      document.body.style.overflow = 'hidden';
    }

    return () => {
      document.removeEventListener('keydown', handleKeyDown);
      document.body.style.overflow = '';
    };
  }, [open, onClose]);

  if (!badge) return null;

  // Get icon component
  const getIcon = () => {
    // Null safety check for iconName
    if (!badge.iconName) {
      return <Trophy className="h-16 w-16" />;
    }

    const iconName = badge.iconName
      .split('-')
      .map((word) => word.charAt(0).toUpperCase() + word.slice(1))
      .join('');

    const IconComponent = (LucideIcons as any)[iconName];
    if (IconComponent) {
      return <IconComponent className="h-16 w-16" />;
    }
    return <Trophy className="h-16 w-16" />;
  };

  // Format absolute and relative dates (AC-6)
  const formatDate = (): string => {
    const date = new Date(badge.awardedAt);
    const absolute = date.toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    });
    const relative = formatDistanceToNow(date, { addSuffix: true });
    return `${absolute} (${relative})`;
  };

  const tierGradient =
    badge.points >= 150
      ? 'bg-gradient-to-br from-[#FFD700] to-[#FFA500]'
      : badge.points >= 50
        ? 'bg-gradient-to-br from-[#C0C0C0] to-[#A8A8A8]'
        : 'bg-gradient-to-br from-[#CD7F32] to-[#A0522D]';

  return (
    <Dialog open={open} onOpenChange={onClose}>
      <DialogContent
        className="w-full h-full sm:h-auto sm:max-w-md max-h-[90vh] overflow-y-auto sm:rounded-lg rounded-none p-6"
        aria-modal="true"
        role="dialog"
      >
        <DialogHeader>
          <div className="flex items-center justify-center mb-4">
            <div
              className={`h-24 w-24 rounded-full ${tierGradient} flex items-center justify-center text-white shadow-lg`}
            >
              {getIcon()}
            </div>
          </div>
          <DialogTitle className="text-center text-2xl" id="badge-modal-title">
            {badge.name}
          </DialogTitle>
        </DialogHeader>

        <div className="space-y-4 mt-4">
          {/* Points */}
          <div className="flex items-center justify-between py-3 border-t">
            <span className="text-sm font-medium text-muted-foreground">Points Value</span>
            <span className="text-lg font-bold text-primary">{badge.points} points</span>
          </div>

          {/* Description */}
          <div className="py-3 border-t">
            <h4 className="text-sm font-semibold mb-2 flex items-center gap-2">
              <span className="text-base">📋</span>
              What This Badge Represents
            </h4>
            <p className="text-sm text-muted-foreground leading-relaxed">{badge.description}</p>
          </div>

          {/* Criteria */}
          <div className="py-3 border-t">
            <h4 className="text-sm font-semibold mb-2 flex items-center gap-2">
              <span className="text-base">✅</span>
              How to Earn This Badge
            </h4>
            <p className="text-sm text-muted-foreground leading-relaxed">{badge.criteria}</p>
          </div>

          {/* Category */}
          <div className="py-3 border-t">
            <h4 className="text-sm font-semibold mb-2 flex items-center gap-2">
              <span className="text-base">🏷️</span>
              Badge Category
            </h4>
            <span className="inline-flex items-center px-3 py-1 rounded-full text-xs font-medium bg-primary/10 text-primary">
              {badge.category}
            </span>
          </div>

          {/* Awarded Date */}
          <div className="py-3 border-t">
            <h4 className="text-sm font-semibold mb-2 flex items-center gap-2">
              <span className="text-base">🎉</span>
              Achievement Unlocked
            </h4>
            <p className="text-sm text-muted-foreground">{formatDate()}</p>
          </div>
        </div>

        <Button ref={closeButtonRef} onClick={onClose} className="w-full mt-4" autoFocus>
          Close
        </Button>
      </DialogContent>
    </Dialog>
  );
}

/**
 * Loading skeleton component
 */
function LoadingSkeleton() {
  return (
    <Card className="overflow-hidden border-2">
      <CardHeader className="bg-gradient-to-r from-gray-50 to-slate-50 dark:from-gray-950/20 dark:to-slate-950/20">
        <CardTitle className="flex items-center gap-3">
          <div className="p-2 bg-gradient-to-br from-gray-400 to-slate-400 rounded-lg">
            <Award className="h-5 w-5 text-white" />
          </div>
          <div>
            <span className="text-xl font-bold">Achievement Badges</span>
            <div className="h-4 w-32 bg-muted animate-pulse rounded mt-1" />
          </div>
        </CardTitle>
      </CardHeader>
      <CardContent className="pt-6">
        <div className="grid grid-cols-3 sm:grid-cols-4 lg:grid-cols-6 gap-4">
          {[...Array(6)].map((_, i) => (
            <div
              key={i}
              className="aspect-square rounded-lg bg-gradient-to-br from-muted to-muted/50 animate-pulse"
            />
          ))}
        </div>
      </CardContent>
    </Card>
  );
}
