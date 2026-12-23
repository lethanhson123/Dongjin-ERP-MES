/**
 * Mở cửa sổ popup theo cách RAD (site.js OpenWindowByURL).
 * Trả về Window để caller có thể điều hướng sau khi xử lý async, hoặc biết popup bị chặn.
 */
export function OpenWindowByURL(url: string, paddingX = 50, paddingY = 50): Window | null {
  if (window.innerWidth < 768) {
    return window.open(url, '_blank');
  }
  const width = screen.width - paddingX * 2;
  const height = screen.height - paddingY * 2;
  const left = (screen.width - width) / 2;
  const top = (screen.height - height) / 2;
  return window.open(url, '_blank',
    'location=yes,height=' + height + ',width=' + width + ',scrollbars=yes,status=yes,toolbar=yes,top=' + top + ',left=' + left);
}
