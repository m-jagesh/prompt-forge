/**
 * Centralized Icon Exports for Tree-Shaking
 *
 * IMPORTANT: Always import icons from this file, not directly from lucide-react!
 *
 * ✅ DO THIS:
 *   import { User, Settings, Home } from '@shared/icons';
 *
 * ❌ DON'T DO THIS:
 *   import { User, Settings, Home } from '@shared/icons';
 *
 * WHY? Direct imports from lucide-react include the entire icon set (~200 KB).
 * This barrel export uses ESM imports which enables proper tree-shaking,
 * reducing the bundle size by ~200 KB.
 *
 * ADDING NEW ICONS:
 * 1. Find the icon name in PascalCase (e.g., UserCircle, ChevronDown)
 * 2. Convert to kebab-case for the import path (e.g., user-circle, chevron-down)
 * 3. Add the export below in alphabetical order:
 *    export { default as IconName } from 'lucide-react/dist/esm/icons/icon-name';
 *
 * @see https://lucide.dev/icons for all available icons
 */

// A
export { default as Activity } from 'lucide-react/dist/esm/icons/activity';
export { default as AlertCircle } from 'lucide-react/dist/esm/icons/alert-circle';
export { default as AlertTriangle } from 'lucide-react/dist/esm/icons/alert-triangle';
export { default as ArrowDown } from 'lucide-react/dist/esm/icons/arrow-down';
export { default as ArrowDownUp } from 'lucide-react/dist/esm/icons/arrow-down-up';
export { default as ArrowLeft } from 'lucide-react/dist/esm/icons/arrow-left';
export { default as ArrowRight } from 'lucide-react/dist/esm/icons/arrow-right';
export { default as ArrowUp } from 'lucide-react/dist/esm/icons/arrow-up';
export { default as AtSign } from 'lucide-react/dist/esm/icons/at-sign';
export { default as Award } from 'lucide-react/dist/esm/icons/award';

// B
export { default as Ban } from 'lucide-react/dist/esm/icons/ban';
export { default as BarChart3 } from 'lucide-react/dist/esm/icons/bar-chart-3';
export { default as Bell } from 'lucide-react/dist/esm/icons/bell';
export { default as Bookmark } from 'lucide-react/dist/esm/icons/bookmark';

// C
export { default as Calculator } from 'lucide-react/dist/esm/icons/calculator';
export { default as Calendar, default as CalendarIcon } from 'lucide-react/dist/esm/icons/calendar';
export { default as CalendarDays } from 'lucide-react/dist/esm/icons/calendar-days';
export { default as Check } from 'lucide-react/dist/esm/icons/check';
export { default as CheckCircle } from 'lucide-react/dist/esm/icons/check-circle';
export { default as CheckCircle2 } from 'lucide-react/dist/esm/icons/check-circle-2';
export { default as ChevronDown } from 'lucide-react/dist/esm/icons/chevron-down';
export { default as ChevronLeft } from 'lucide-react/dist/esm/icons/chevron-left';
export { default as ChevronRight } from 'lucide-react/dist/esm/icons/chevron-right';
export { default as ChevronUp } from 'lucide-react/dist/esm/icons/chevron-up';
export { default as Circle } from 'lucide-react/dist/esm/icons/circle';
export { default as Clock } from 'lucide-react/dist/esm/icons/clock';
export { default as Code2 } from 'lucide-react/dist/esm/icons/code-2';
export { default as Copy } from 'lucide-react/dist/esm/icons/copy';
export { default as Crown } from 'lucide-react/dist/esm/icons/crown';

// D
export { default as Database } from 'lucide-react/dist/esm/icons/database';
export { default as Dot } from 'lucide-react/dist/esm/icons/dot';
export { default as Download } from 'lucide-react/dist/esm/icons/download';

// E
export { default as Edit } from 'lucide-react/dist/esm/icons/edit';
export { default as ExternalLink } from 'lucide-react/dist/esm/icons/external-link';
export { default as Eye } from 'lucide-react/dist/esm/icons/eye';
export { default as EyeOff } from 'lucide-react/dist/esm/icons/eye-off';

// F
export { default as FileEdit } from 'lucide-react/dist/esm/icons/file-edit';
export { default as FileSearch } from 'lucide-react/dist/esm/icons/file-search';
export { default as FileText } from 'lucide-react/dist/esm/icons/file-text';
export { default as Filter } from 'lucide-react/dist/esm/icons/filter';
export { default as Flag } from 'lucide-react/dist/esm/icons/flag';
export { default as Flame } from 'lucide-react/dist/esm/icons/flame';

// G
export { default as GitCompare } from 'lucide-react/dist/esm/icons/git-compare';
export { default as GripVertical } from 'lucide-react/dist/esm/icons/grip-vertical';

// H
export { default as Heart } from 'lucide-react/dist/esm/icons/heart';
export { default as HelpCircle } from 'lucide-react/dist/esm/icons/help-circle';
export { default as History } from 'lucide-react/dist/esm/icons/history';
export { default as Home } from 'lucide-react/dist/esm/icons/home';

// I
export { default as Info } from 'lucide-react/dist/esm/icons/info';

// K
export { default as KeyRound } from 'lucide-react/dist/esm/icons/key-round';

// L
export { default as LayoutDashboard } from 'lucide-react/dist/esm/icons/layout-dashboard';
export { default as Loader2 } from 'lucide-react/dist/esm/icons/loader-2';
export { default as Lock } from 'lucide-react/dist/esm/icons/lock';
export { default as LogIn } from 'lucide-react/dist/esm/icons/log-in';
export { default as LogOut } from 'lucide-react/dist/esm/icons/log-out';

// M
export { default as Mail } from 'lucide-react/dist/esm/icons/mail';
export { default as Medal } from 'lucide-react/dist/esm/icons/medal';
export { default as MessageCircle } from 'lucide-react/dist/esm/icons/message-circle';
export { default as MessageSquare } from 'lucide-react/dist/esm/icons/message-square';
export { default as MessageSquareOff } from 'lucide-react/dist/esm/icons/message-square-off';
export { default as Minus } from 'lucide-react/dist/esm/icons/minus';
export { default as Moon } from 'lucide-react/dist/esm/icons/moon';
export { default as MoreHorizontal } from 'lucide-react/dist/esm/icons/more-horizontal';
export { default as MoreVertical } from 'lucide-react/dist/esm/icons/more-vertical';

// N
export { default as Newspaper } from 'lucide-react/dist/esm/icons/newspaper';

// P
export { default as PanelLeft } from 'lucide-react/dist/esm/icons/panel-left';
export { default as Pencil } from 'lucide-react/dist/esm/icons/pencil';
export { default as Plus } from 'lucide-react/dist/esm/icons/plus';
export { default as PlusCircle } from 'lucide-react/dist/esm/icons/plus-circle';
export { default as Printer } from 'lucide-react/dist/esm/icons/printer';

// R
export { default as Radio } from 'lucide-react/dist/esm/icons/radio';
export { default as RefreshCw } from 'lucide-react/dist/esm/icons/refresh-cw';
export { default as RotateCcw } from 'lucide-react/dist/esm/icons/rotate-ccw';
export { default as Route } from 'lucide-react/dist/esm/icons/route';
export { default as Rss } from 'lucide-react/dist/esm/icons/rss';

// S
export { default as Save } from 'lucide-react/dist/esm/icons/save';
export { default as Search } from 'lucide-react/dist/esm/icons/search';
export { default as Settings } from 'lucide-react/dist/esm/icons/settings';
export { default as Share2 } from 'lucide-react/dist/esm/icons/share-2';
export { default as Shield } from 'lucide-react/dist/esm/icons/shield';
export { default as ShieldAlert } from 'lucide-react/dist/esm/icons/shield-alert';
export { default as SlidersHorizontal } from 'lucide-react/dist/esm/icons/sliders-horizontal';
export { default as Sparkles } from 'lucide-react/dist/esm/icons/sparkles';
export { default as Sprout } from 'lucide-react/dist/esm/icons/sprout';
export { default as Star } from 'lucide-react/dist/esm/icons/star';
export { default as Sun } from 'lucide-react/dist/esm/icons/sun';

// T
export { default as Target } from 'lucide-react/dist/esm/icons/target';
export { default as ThumbsDown } from 'lucide-react/dist/esm/icons/thumbs-down';
export { default as ThumbsUp } from 'lucide-react/dist/esm/icons/thumbs-up';
export { default as Trash2 } from 'lucide-react/dist/esm/icons/trash-2';
export { default as TrendingDown } from 'lucide-react/dist/esm/icons/trending-down';
export { default as TrendingUp } from 'lucide-react/dist/esm/icons/trending-up';
export { default as Trophy } from 'lucide-react/dist/esm/icons/trophy';

// U
export { default as Unlock } from 'lucide-react/dist/esm/icons/unlock';
export { default as User } from 'lucide-react/dist/esm/icons/user';
export { default as UserCheck } from 'lucide-react/dist/esm/icons/user-check';
export { default as UserCircle } from 'lucide-react/dist/esm/icons/user-circle';
export { default as UserMinus } from 'lucide-react/dist/esm/icons/user-minus';
export { default as UserPlus } from 'lucide-react/dist/esm/icons/user-plus';
export { default as UserX } from 'lucide-react/dist/esm/icons/user-x';
export { default as Users } from 'lucide-react/dist/esm/icons/users';

// X
export { default as X } from 'lucide-react/dist/esm/icons/x';
export { default as XCircle } from 'lucide-react/dist/esm/icons/x-circle';

// Z
export { default as Zap } from 'lucide-react/dist/esm/icons/zap';

/**
 * Total icons exported: ~100 (vs 400+ in full lucide-react)
 * Expected bundle savings: ~200 KB
 *
 * Last updated: November 14, 2025 (PERF-013)
 */
