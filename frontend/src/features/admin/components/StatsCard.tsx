/**
 * StatsCard Component
 * Reusable card for displaying dashboard statistics
 */

import { cn } from '@shared/lib/utils';
import { Badge } from '@shared/ui/badge';
import { Card, CardContent, CardHeader, CardTitle } from '@shared/ui/card';
import {
  Activity,
  AlertCircle,
  CheckCircle,
  Clock,
  EyeOff,
  FileText,
  LucideIcon,
  MessageSquare,
  PlusCircle,
  Shield,
  ShieldAlert,
  ThumbsUp,
  UserPlus,
  Users,
} from '@shared/icons';

// Icon mapping
const iconMap: Record<string, LucideIcon> = {
  users: Users,
  'user-plus': UserPlus,
  activity: Activity,
  shield: Shield,
  'file-text': FileText,
  'plus-circle': PlusCircle,
  'message-square': MessageSquare,
  'thumbs-up': ThumbsUp,
  'alert-circle': AlertCircle,
  'check-circle': CheckCircle,
  'eye-off': EyeOff,
  'shield-alert': ShieldAlert,
  clock: Clock,
};

// Color variants
const colorVariants = {
  blue: {
    bg: 'bg-blue-500/10',
    text: 'text-blue-600 dark:text-blue-400',
  },
  green: {
    bg: 'bg-green-500/10',
    text: 'text-green-600 dark:text-green-400',
  },
  purple: {
    bg: 'bg-purple-500/10',
    text: 'text-purple-600 dark:text-purple-400',
  },
  orange: {
    bg: 'bg-orange-500/10',
    text: 'text-orange-600 dark:text-orange-400',
  },
  red: {
    bg: 'bg-red-500/10',
    text: 'text-red-600 dark:text-red-400',
  },
};

export interface StatsCardProps {
  /** Card title */
  title: string;
  /** Main value to display */
  value: number | string;
  /** Icon name from iconMap */
  icon: string;
  /** Color variant */
  color: 'blue' | 'green' | 'purple' | 'orange' | 'red';
  /** Subtitle/description text */
  subtitle?: string;
  /** Optional badge */
  badge?: {
    text: string;
    variant?: 'default' | 'secondary' | 'destructive' | 'outline';
  };
  /** Optional className */
  className?: string;
}

/**
 * StatsCard - Displays a single statistic with icon, title, value, and subtitle
 */
export function StatsCard({
  title,
  value,
  icon,
  color,
  subtitle,
  badge,
  className,
}: StatsCardProps) {
  const Icon = iconMap[icon] || Activity;
  const colorClass = colorVariants[color];

  // Format value if it's a number
  const displayValue = typeof value === 'number' ? value.toLocaleString() : value;

  return (
    <Card className={cn('relative overflow-hidden', className)}>
      <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
        <CardTitle className="text-sm font-medium">{title}</CardTitle>
        <div className={cn('h-8 w-8 rounded-lg flex items-center justify-center', colorClass.bg)}>
          <Icon className={cn('h-4 w-4', colorClass.text)} />
        </div>
      </CardHeader>
      <CardContent>
        <div className="flex items-baseline justify-between">
          <div className="text-2xl font-bold">{displayValue}</div>
          {badge && (
            <Badge variant={badge.variant || 'default'} className="ml-2">
              {badge.text}
            </Badge>
          )}
        </div>
        {subtitle && <p className="text-xs text-muted-foreground mt-1">{subtitle}</p>}
      </CardContent>
    </Card>
  );
}
