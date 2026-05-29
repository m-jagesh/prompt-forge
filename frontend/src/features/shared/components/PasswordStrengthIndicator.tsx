/**
 * PasswordStrengthIndicator Component
 *
 * Visual indicator showing password strength with color-coded meter and requirement checklist.
 * Calculates strength based on multiple criteria: length, character types, complexity.
 *
 * Strength Levels:
 * - Weak (0-25%): Red - Missing multiple requirements
 * - Medium (26-50%): Yellow - Basic requirements met
 * - Strong (51-75%): Light Green - Good password
 * - Very Strong (76-100%): Dark Green - Excellent password
 *
 * Requirements Checked:
 * - At least 8 characters
 * - Contains uppercase letter
 * - Contains lowercase letter
 * - Contains number
 * - Contains special character
 *
 * @example
 * ```tsx
 * <PasswordStrengthIndicator password={userPassword} />
 * ```
 */

import { cn } from '@shared/lib/utils';
import { Check, X } from 'lucide-react';
import { useMemo } from 'react';

export interface PasswordStrengthIndicatorProps {
  /**
   * The password to evaluate
   */
  password: string;
  /**
   * Additional CSS classes
   */
  className?: string;
  /**
   * Show detailed requirement checklist
   * @default true
   */
  showChecklist?: boolean;
}

interface PasswordRequirement {
  label: string;
  met: boolean;
}

interface StrengthResult {
  score: number; // 0-100
  level: 'weak' | 'medium' | 'strong' | 'very-strong';
  label: string;
  color: string;
  requirements: PasswordRequirement[];
}

/**
 * Calculate password strength based on multiple criteria
 */
function calculatePasswordStrength(password: string): StrengthResult {
  if (!password) {
    return {
      score: 0,
      level: 'weak',
      label: 'Too weak',
      color: 'bg-red-500',
      requirements: [],
    };
  }

  // Define requirements
  const requirements: PasswordRequirement[] = [
    {
      label: 'At least 8 characters',
      met: password.length >= 8,
    },
    {
      label: 'Contains uppercase letter (A-Z)',
      met: /[A-Z]/.test(password),
    },
    {
      label: 'Contains lowercase letter (a-z)',
      met: /[a-z]/.test(password),
    },
    {
      label: 'Contains number (0-9)',
      met: /\d/.test(password),
    },
    {
      label: 'Contains special character (!@#$%...)',
      met: /[^A-Za-z0-9]/.test(password),
    },
  ];

  // Calculate score (each requirement = 20%)
  const metCount = requirements.filter((r) => r.met).length;
  const score = (metCount / requirements.length) * 100;

  // Determine level and styling
  let level: StrengthResult['level'];
  let label: string;
  let color: string;

  if (score <= 25) {
    level = 'weak';
    label = 'Weak';
    color = 'bg-red-500';
  } else if (score <= 50) {
    level = 'medium';
    label = 'Medium';
    color = 'bg-yellow-500';
  } else if (score <= 75) {
    level = 'strong';
    label = 'Strong';
    color = 'bg-green-500';
  } else {
    level = 'very-strong';
    label = 'Very Strong';
    color = 'bg-green-600';
  }

  return {
    score,
    level,
    label,
    color,
    requirements,
  };
}

/**
 * Password strength indicator with visual meter and checklist
 */
export function PasswordStrengthIndicator({
  password,
  className,
  showChecklist = true,
}: PasswordStrengthIndicatorProps) {
  const strength = useMemo(() => calculatePasswordStrength(password), [password]);

  if (!password) {
    return null;
  }

  return (
    <div className={cn('space-y-2', className)}>
      {/* Strength Meter */}
      <div className="space-y-1">
        <div className="flex items-center justify-between text-xs">
          <span className="text-muted-foreground">Password strength:</span>
          <span
            className={cn(
              'font-medium',
              strength.level === 'weak' && 'text-red-600',
              strength.level === 'medium' && 'text-yellow-600',
              strength.level === 'strong' && 'text-green-600',
              strength.level === 'very-strong' && 'text-green-700'
            )}
          >
            {strength.label}
          </span>
        </div>

        {/* Progress Bar */}
        <div className="h-2 w-full bg-muted rounded-full overflow-hidden">
          <div
            className={cn('h-full transition-all duration-300 ease-out', strength.color)}
            style={{ width: `${strength.score}%` }}
          />
        </div>
      </div>

      {/* Requirements Checklist */}
      {showChecklist && strength.requirements.length > 0 && (
        <div className="space-y-1">
          {strength.requirements.map((req, index) => (
            <div
              key={index}
              className={cn(
                'flex items-center gap-2 text-xs transition-colors',
                req.met ? 'text-green-600' : 'text-muted-foreground'
              )}
            >
              {req.met ? (
                <Check className="h-3 w-3 flex-shrink-0" />
              ) : (
                <X className="h-3 w-3 flex-shrink-0" />
              )}
              <span>{req.label}</span>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
