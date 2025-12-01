<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { api } from '../api.ts';
import type { ProductDto } from '../types.ts';

const products = ref<ProductDto[]>([]);
const loading = ref(false);
const error = ref('');
const addingProductId = ref<number | null>(null);

const emit = defineEmits<{ (event: 'cart-updated'): void }>();

const loadProducts = async () => {
  loading.value = true;
  error.value = '';

  try {
    const response = await api.get<ProductDto[]>('/api/products');
    products.value = response.data;
  } catch (err) {
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    error.value =
      (err as any)?.response?.data?.message ?? 'Không tải được danh sách sản phẩm.';
  } finally {
    loading.value = false;
  }
};

const addToCart = async (productId: number) => {
  if (addingProductId.value) return;
  addingProductId.value = productId;

  try {
    await api.post('/api/cart', { productId, quantity: 1 });
    emit('cart-updated');
  } finally {
    addingProductId.value = null;
  }
};

onMounted(loadProducts);
</script>

<template>
  <section>
    <p class="section-title">Showroom Siêu Xe</p>
    <div v-if="loading" class="text-muted">Đang tải sản phẩm…</div>
    <div v-if="error" class="text-muted">{{ error }}</div>
    <div v-if="!loading && products.length === 0" class="text-muted">
      Chưa có sản phẩm nào có sẵn.
    </div>

    <div class="product-grid">
      <article v-for="product in products" :key="product.id" class="product-card">
        <h3>{{ product.name }}</h3>
        <p class="price">{{ product.price.toLocaleString('vi-VN', { style: 'currency', currency: 'VND' }) }}</p>
        <button class="cta" type="button" :disabled="addingProductId === product.id" @click="addToCart(product.id)">
          <span v-if="addingProductId !== product.id">Add to Cart</span>
          <span v-else>Đang thêm…</span>
        </button>
      </article>
    </div>
  </section>
</template>

