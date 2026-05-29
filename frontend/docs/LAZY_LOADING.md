# Lazy Loading Images

## Overview

The `LazyImage` component implements efficient image lazy loading using the Intersection Observer API. Images only load when they're about to enter the viewport, significantly improving initial page load times and reducing bandwidth consumption.

## Usage

### Basic Usage

```tsx
import { LazyImage } from '@shared/components';

<LazyImage
  src="/path/to/image.jpg"
  alt="Descriptive alt text"
  className="w-full h-auto rounded-lg"
/>
```

### With Fallback

```tsx
import { LazyImage } from '@shared/components';
import { UserCircle } from 'lucide-react';

<LazyImage
  src="/api/users/avatar/123.jpg"
  alt="User avatar"
  className="h-10 w-10 rounded-full"
  fallback={<UserCircle className="h-10 w-10 text-muted-foreground" />}
/>
```

### With Custom Threshold

```tsx
<LazyImage
  src="/api/prompts/thumbnail/456.jpg"
  alt="Prompt thumbnail"
  className="w-full h-48 object-cover"
  threshold={300} // Start loading 300px before entering viewport
/>
```

### With Event Handlers

```tsx
<LazyImage
  src="/image.jpg"
  alt="Image"
  onLoad={() => console.log('Image loaded!')}
  onError={() => console.log('Failed to load image')}
/>
```

## Component API

### Props

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `src` | `string` | - | **Required**. Image source URL |
| `alt` | `string` | - | **Required**. Alternative text for accessibility |
| `className` | `string` | - | CSS classes for the image |
| `placeholderClassName` | `string` | - | CSS classes for the loading skeleton |
| `threshold` | `number` | `200` | Distance in pixels before viewport to start loading |
| `onLoad` | `() => void` | - | Callback when image loads successfully |
| `onError` | `() => void` | - | Callback when image fails to load |
| `fallback` | `React.ReactNode` | - | Custom component to show on error |
| ...rest | `ImgHTMLAttributes` | - | All standard img attributes supported |

## Best Practices

### 1. Always Provide Alt Text

```tsx
// ✅ Good
<LazyImage src="/image.jpg" alt="Description of the image" />

// ❌ Bad
<LazyImage src="/image.jpg" alt="" />
```

### 2. Use Appropriate Threshold

```tsx
// For above-the-fold content
<LazyImage src="/hero.jpg" alt="Hero" threshold={500} />

// For below-the-fold content
<LazyImage src="/footer.jpg" alt="Footer" threshold={100} />
```

### 3. Provide Fallbacks for Critical Images

```tsx
// ✅ Good - has fallback
<LazyImage
  src="/user/avatar.jpg"
  alt="User avatar"
  fallback={<DefaultAvatar />}
/>

// ❌ Less ideal - shows generic error
<LazyImage src="/user/avatar.jpg" alt="User avatar" />
```

### 4. Use ClassName for Sizing

```tsx
// ✅ Good - prevents layout shift
<LazyImage
  src="/image.jpg"
  alt="Image"
  className="w-full h-48 object-cover"
/>

// ❌ Bad - may cause layout shift
<LazyImage src="/image.jpg" alt="Image" />
```

## How It Works

1. **Intersection Observer**: Detects when image container enters viewport
2. **Threshold**: Starts loading N pixels before image becomes visible
3. **Loading State**: Shows animated skeleton while loading
4. **Error Handling**: Shows fallback or error message if load fails
5. **Cleanup**: Automatically disconnects observer on unmount

## Performance Benefits

- **Faster Initial Load**: Only loads visible images
- **Reduced Bandwidth**: Saves bandwidth for off-screen images
- **Better UX**: Shows loading states instead of broken images
- **Memory Efficient**: Cleans up observers when components unmount

## Browser Support

- **Intersection Observer**: 98%+ of browsers
- **Native Lazy Loading**: 94%+ of browsers (used as fallback)
- Gracefully degrades in older browsers

## Future Enhancements

Planned improvements:
- Progressive image loading (blur-up effect)
- Automatic WebP conversion
- Responsive images (srcset/sizes)
- Image CDN integration

## Examples

### User Avatar

```tsx
<LazyImage
  src={`/api/users/${userId}/avatar`}
  alt={`${userName}'s avatar`}
  className="h-12 w-12 rounded-full border-2 border-border"
  fallback={
    <div className="h-12 w-12 rounded-full bg-muted flex items-center justify-center">
      <User className="h-6 w-6 text-muted-foreground" />
    </div>
  }
/>
```

### Prompt Thumbnail (Future)

```tsx
<LazyImage
  src={`/api/prompts/${promptId}/thumbnail`}
  alt={promptTitle}
  className="w-full aspect-video object-cover rounded-lg"
  threshold={300}
/>
```

### Badge Icon (Future)

```tsx
<LazyImage
  src={`/api/badges/${badgeId}/icon.svg`}
  alt={badgeName}
  className="h-8 w-8"
/>
```

## Testing

The component includes:
- ✅ Unit tests with React Testing Library
- ✅ Intersection Observer mocking
- ✅ Loading state tests
- ✅ Error state tests
- ✅ Accessibility tests

Run tests:
```bash
npm test LazyImage
```

## Notes

- This is a **preventive optimization** - ready for when images are added
- No breaking changes to existing code
- Opt-in component - use where images will be added
- Native lazy loading used as fallback for older browsers
