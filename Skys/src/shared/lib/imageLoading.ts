const imageSelector = 'img[data-image-loading]';

function setImageState(image: HTMLImageElement): void {
  const frame = image.closest<HTMLElement>('[data-image-frame]');
  if (!frame) return;

  const state = image.naturalWidth > 0 ? 'loaded' : 'error';
  image.dataset.imageState = state;
  frame.dataset.imageState = state;
}

export function initImageLoading(): void {
  if (typeof document === 'undefined') return;

  const scope = window as unknown as Record<string, boolean>;
  if (!scope.__skysImageLoadingBound) {
    scope.__skysImageLoadingBound = true;

    const handleImageEvent = (event: Event) => {
      const image = event.target;
      if (image instanceof HTMLImageElement && image.matches(imageSelector)) {
        setImageState(image);
      }
    };

    document.addEventListener('load', handleImageEvent, true);
    document.addEventListener('error', handleImageEvent, true);
  }

  document.querySelectorAll<HTMLImageElement>(imageSelector).forEach((image) => {
    if (image.complete) setImageState(image);
  });
}
