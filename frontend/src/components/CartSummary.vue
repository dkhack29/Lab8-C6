<script setup lang="ts">
import { computed, ref, watch } from 'vue';
import { api } from '../api.ts';
import type { CartItemDto } from '../types.ts';

const props = defineProps<{ refreshKey: number }>();

const items = ref<CartItemDto[]>([]);
const loading = ref(false);
const error = ref('');
const removingId = ref<number | null>(null);

const fetchCart = async () => {
  loading.value = true;
  error.value = '';

  try {
    const response = await api.get<CartItemDto[]>('/api/cart');
    items.value = response.data;
  } catch (err) {
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    error.value = (err as any)?.response?.data?.message ?? 'Không tải được giỏ hàng.';
  } finally {
    loading.value = false;
  }
};

const removeItem = async (itemId: number) => {
  removingId.value = itemId;
  try {
    await api.delete(`/api/cart/${itemId}`);
    await fetchCart();
  } finally {
    removingId.value = null;
  }
};

watch(
  () => props.refreshKey,
  () => {
    fetchCart();
  },
  { immediate: true }
);

const totalAmount = computed(() =>
  items.value.reduce((acc, item) => acc + item.total, 0)
);
</script>

<template>
  <section>
    <p class="section-title">Giỏ hàng</p>
    <div v-if="loading" class="text-muted">Đang tải giỏ hàng…</div>
    <div v-if="error" class="text-muted">{{ error }}</div>

    <table v-if="!loading && items.length" class="cart-table">
      <thead>
        <tr>
          <th>Sản phẩm</th>
          <th>Đơn giá</th>
          <th>Số lượng</th>
          <th>Tổng</th>
          <th></th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td>{{ item.productName }}</td>
          <td>{{ item.unitPrice.toLocaleString('vi-VN', { style: 'currency', currency: 'VND' }) }}</td>
          <td>{{ item.quantity }}</td>
          <td>{{ item.total.toLocaleString('vi-VN', { style: 'currency', currency: 'VND' }) }}</td>
          <td>
            <button
              class="remove-btn"
              type="button"
              :disabled="removingId === item.id"
              @click="removeItem(item.id)"
            >
              <span v-if="removingId !== item.id">Remove</span>
              <span v-else>Đang xóa…</span>
            </button>
          </td>
        </tr>
      </tbody>
    </table>

    <p v-if="!loading && !items.length" class="text-muted">Chưa có sản phẩm trong giỏ.</p>

    <div class="cart-summary" v-if="items.length">
      <span class="label">Tổng thanh toán</span>
      <span>{{ totalAmount.toLocaleString('vi-VN', { style: 'currency', currency: 'VND' }) }}</span>
    </div>
  </section>
</template>

