/**
 * PasswordInput Component
 *
 * A password input field with visibility toggle (show/hide password).
 * Extends the base Input component with an eye icon button.
 *
 * Features:
 * - Toggle password visibility with eye/eye-off icon
 * - Maintains all standard Input props
 * - Accessible with proper ARIA labels
 * - Can be used in login, signup, password reset forms
 *
 * @example
 * ```tsx
 * <PasswordInput
 *   id="password"
 *   value={password}
 *   onChange={handleChange}
 *   placeholder="Enter password"
 * />
 * ```
 */

import { cn } from '@shared/lib/utils';
import { Button } from '@shared/ui/button';
import { Input } from '@shared/ui/input';
import { Eye, EyeOff } from 'lucide-react';
import { forwardRef, useState } from 'react';

export interface PasswordInputProps
  extends Omit<React.InputHTMLAttributes<HTMLInputElement>, 'type'> {
  /**
   * Additional CSS classes for the input
   */
  className?: string;
}

/**
 * Password input with show/hide toggle
 */
export const PasswordInput = forwardRef<HTMLInputElement, PasswordInputProps>(
  ({ className, ...props }, ref) => {
    const [showPassword, setShowPassword] = useState(false);

    const togglePasswordVisibility = () => {
      setShowPassword((prev) => !prev);
    };

    return (
      <div className="relative">
        <Input
          type={showPassword ? 'text' : 'password'}
          className={cn('pr-10', className)}
          ref={ref}
          {...props}
        />
        <Button
          type="button"
          variant="ghost"
          size="sm"
          className="absolute right-0 top-0 h-full px-3 py-2 hover:bg-transparent"
          onClick={togglePasswordVisibility}
          aria-label={showPassword ? 'Hide password' : 'Show password'}
          tabIndex={-1}
        >
          {showPassword ? (
            <EyeOff className="h-4 w-4 text-muted-foreground" />
          ) : (
            <Eye className="h-4 w-4 text-muted-foreground" />
          )}
        </Button>
      </div>
    );
  }
);

PasswordInput.displayName = 'PasswordInput';
