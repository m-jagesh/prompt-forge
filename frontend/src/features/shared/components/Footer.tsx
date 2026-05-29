import { Code2 } from '@shared/icons';

export const Footer = () => {
  const currentYear = new Date().getFullYear();
  const appVersion = import.meta.env.VITE_APP_VERSION || '1.0.0';

  return (
    <footer className="border-t border-border/30 bg-muted/20 mt-auto">
      <div className="container mx-auto px-4 py-4">
        <div className="flex flex-col md:flex-row items-center justify-between gap-3 text-sm text-muted-foreground">
          {/* Logo and Copyright */}
          <div className="flex items-center gap-2">
            <Code2 className="w-5 h-5 text-primary" />
            <span className="font-medium">Prompt Connect</span>
            <span className="hidden sm:inline">© {currentYear}</span>
            <span className="hidden md:inline text-xs">• v{appVersion}</span>
          </div>

          {/* Links */}
          <div className="flex items-center gap-4">
            <a href="#" className="hover:text-foreground transition-colors">
              About
            </a>
            <a href="#" className="hover:text-foreground transition-colors">
              Terms
            </a>
            <a href="#" className="hover:text-foreground transition-colors">
              Privacy
            </a>
          </div>
        </div>
      </div>
    </footer>
  );
};
