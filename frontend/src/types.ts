export interface ProductDto {
  id: number;
  name: string;
  price: number;
}

export interface CartItemDto {
  id: number;
  productId: number;
  productName: string;
  unitPrice: number;
  quantity: number;
  total: number;
}

