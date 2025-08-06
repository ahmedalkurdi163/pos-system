import { CanActivateFn } from '@angular/router';

export const productDetailGuard: CanActivateFn = (route, state) => {
  var productId = Number(route.paramMap.get('id'));
  if (isNaN(productId) || productId < 0) {
    alert('Invalid product ID:');
    return false; // Prevent navigation if the ID is invalid
  }
  return true;
};
