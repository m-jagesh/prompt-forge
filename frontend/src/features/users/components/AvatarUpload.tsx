import { cn } from '@shared/lib/utils';
import { Button } from '@shared/ui/button';
import { Loader2, Upload, X } from 'lucide-react';
import { useCallback, useState } from 'react';
import { useDropzone } from 'react-dropzone';

/**
 * Avatar Upload Component
 * FEATURE_026: Avatar upload with drag-and-drop and preview
 */

interface AvatarUploadProps {
  currentAvatarUrl?: string | null;
  onUpload: (file: File) => void;
  onDelete?: () => void;
  isUploading?: boolean;
  isDeleting?: boolean;
  className?: string;
}

const MAX_FILE_SIZE = 5 * 1024 * 1024; // 5 MB
const ACCEPTED_FORMATS = {
  'image/jpeg': ['.jpg', '.jpeg'],
  'image/png': ['.png'],
  'image/webp': ['.webp'],
};

export function AvatarUpload({
  currentAvatarUrl,
  onUpload,
  onDelete,
  isUploading = false,
  isDeleting = false,
  className,
}: AvatarUploadProps) {
  const [preview, setPreview] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  const onDrop = useCallback(
    (acceptedFiles: File[], rejectedFiles: any[]) => {
      setError(null);

      // Handle rejected files
      if (rejectedFiles.length > 0) {
        const rejection = rejectedFiles[0];
        if (rejection.errors[0]?.code === 'file-too-large') {
          setError('File size must be less than 5 MB');
        } else if (rejection.errors[0]?.code === 'file-invalid-type') {
          setError('Only JPG, PNG, and WebP images are allowed');
        } else {
          setError('Invalid file. Please try again.');
        }
        return;
      }

      const file = acceptedFiles[0];
      if (!file) return;

      // Create preview
      const reader = new FileReader();
      reader.onloadend = () => {
        setPreview(reader.result as string);
      };
      reader.readAsDataURL(file);

      // Upload file
      onUpload(file);
    },
    [onUpload]
  );

  const { getRootProps, getInputProps, isDragActive } = useDropzone({
    onDrop,
    accept: ACCEPTED_FORMATS,
    maxSize: MAX_FILE_SIZE,
    multiple: false,
    disabled: isUploading || isDeleting,
  });

  const displayAvatar = preview || currentAvatarUrl;

  return (
    <div className={cn('space-y-4', className)}>
      {/* Avatar Preview */}
      {displayAvatar && (
        <div className="flex items-center gap-4">
          <div className="relative h-24 w-24 overflow-hidden rounded-full border-2 border-gray-200">
            <img src={displayAvatar} alt="Avatar preview" className="h-full w-full object-cover" />
            {isUploading && (
              <div className="absolute inset-0 flex items-center justify-center bg-black/50">
                <Loader2 className="h-6 w-6 animate-spin text-white" />
              </div>
            )}
          </div>
          {onDelete && currentAvatarUrl && !isUploading && (
            <Button
              type="button"
              variant="outline"
              size="sm"
              onClick={onDelete}
              disabled={isDeleting}
            >
              {isDeleting ? (
                <>
                  <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                  Deleting...
                </>
              ) : (
                <>
                  <X className="mr-2 h-4 w-4" />
                  Remove
                </>
              )}
            </Button>
          )}
        </div>
      )}

      {/* Upload Area */}
      <div
        {...getRootProps()}
        className={cn(
          'cursor-pointer rounded-lg border-2 border-dashed p-6 text-center transition-colors',
          isDragActive ? 'border-primary bg-primary/5' : 'border-gray-300 hover:border-gray-400',
          (isUploading || isDeleting) && 'cursor-not-allowed opacity-50',
          error && 'border-red-500'
        )}
      >
        <input {...getInputProps()} />
        <Upload className="mx-auto h-12 w-12 text-gray-400" />
        <p className="mt-2 text-sm font-medium text-gray-700">
          {isDragActive ? 'Drop image here' : 'Drag & drop an image, or click to browse'}
        </p>
        <p className="mt-1 text-xs text-gray-500">JPG, PNG, or WebP (max 5 MB)</p>
      </div>

      {/* Error Message */}
      {error && <p className="text-sm text-red-600">{error}</p>}

      {/* Upload Status */}
      {isUploading && (
        <p className="text-sm text-gray-600">
          <Loader2 className="mr-2 inline h-4 w-4 animate-spin" />
          Processing image...
        </p>
      )}
    </div>
  );
}
