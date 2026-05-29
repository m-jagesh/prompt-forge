/**
 * PageLayout Component
 * Consistent layout wrapper with header and optional footer
 * Use this for all main application pages to ensure consistent UI
 */

import { cn } from '@shared/lib/utils';
import { ReactNode } from 'react';
import { Footer } from './Footer';
import { Header } from './Header';

interface PageLayoutProps {
  children: ReactNode;
  /** Show the submit prompt button in header */
  showSubmitButton?: boolean;
  /** Show navigation links in header */
  showNavigation?: boolean;
  /** Hide search button in header */
  hideSearch?: boolean;
  /** Show footer */
  showFooter?: boolean;
  /** Custom className for the main content area */
  className?: string;
  /** Custom className for the container */
  containerClassName?: string;
  /** Use full width (no container) */
  fullWidth?: boolean;
}

export function PageLayout({
  children,
  showSubmitButton = true,
  showNavigation = true,
  hideSearch = false,
  showFooter = false,
  className,
  containerClassName,
  fullWidth = false,
}: PageLayoutProps) {
  return (
    <div className="min-h-screen flex flex-col bg-background">
      <Header
        showSubmitButton={showSubmitButton}
        showNavigation={showNavigation}
        hideSearch={hideSearch}
      />
      <main className={cn('flex-1', className)}>
        {fullWidth ? (
          children
        ) : (
          <div className={cn('container mx-auto px-4 py-6', containerClassName)}>{children}</div>
        )}
      </main>
      {showFooter && <Footer />}
    </div>
  );
}
