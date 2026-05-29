/**
 * PromptNotFound.tsx
 * Custom 404 page for deleted or non-existent prompts
 * Tasks: T081, T082, T083
 */
import { useNavigate } from 'react-router-dom';
import { AlertTriangle, Home } from '@shared/icons';
import { Button } from '@shared/ui/button';
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from '@shared/ui/card';
import { Alert, AlertDescription } from '@shared/ui/alert';

export default function PromptNotFound() {
  const navigate = useNavigate();

  const handleReturnHome = () => {
    navigate('/');
  };

  return (
    <div className="container mx-auto px-4 py-8 max-w-2xl">
      <Card className="shadow-lg">
        <CardHeader className="text-center">
          <div className="flex justify-center mb-4">
            <div className="rounded-full bg-destructive/10 p-4">
              <AlertTriangle className="w-12 h-12 text-destructive" />
            </div>
          </div>
          <CardTitle className="text-3xl font-bold">Prompt Not Found</CardTitle>
          <CardDescription className="text-lg">
            We couldn't find the prompt you're looking for.
          </CardDescription>
        </CardHeader>

        <CardContent className="space-y-4">
          <Alert className="border-yellow-500 bg-yellow-50 dark:bg-yellow-900/10">
            <AlertTriangle className="h-4 w-4 text-yellow-600 dark:text-yellow-500" />
            <AlertDescription className="text-yellow-800 dark:text-yellow-200">
              <strong>This prompt was removed by its author</strong> or never existed.
            </AlertDescription>
          </Alert>

          <div className="text-center text-muted-foreground">
            <p>The prompt may have been:</p>
            <ul className="list-disc list-inside mt-2 space-y-1 text-left max-w-md mx-auto">
              <li>Deleted by the original author</li>
              <li>Removed due to policy violations</li>
              <li>Never created (invalid link)</li>
            </ul>
          </div>
        </CardContent>

        <CardFooter className="flex justify-center">
          <Button onClick={handleReturnHome} size="lg" className="gap-2">
            <Home className="w-4 h-4" />
            Return to Home
          </Button>
        </CardFooter>
      </Card>
    </div>
  );
}
