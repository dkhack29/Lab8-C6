<template>
  <div class="app-shell">
    <header class="hero glass-panel">
      <div>
        <h1>Showroom siêu xe cao cấp</h1>
        <p class="text-muted">
          Khám phá bộ sưu tập: Apollo Project Evo, Porsche 911 Turbo S, Koenigsegg Jesko, McLaren Artura,
          Ferrari SF90 Stradale, Lamborghini Aventador SVJ. Thêm vào giỏ để đặt cọc xem xe ngay.
        </p>
      </div>
      <div class="hero-actions">
        <span class="chip">Supercar Ready</span>
      </div>
    </header>

    <main class="layout">
      <section class="column glass-panel">
        <ProductList @cart-updated="refreshCart" />
      </section>

      <section class="column stack">
        <div class="glass-panel">
          <CartSummary :refresh-key="cartRefreshKey" />
        </div>
      </section>
    </main>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import ProductList from '../components/ProductList.vue';
import CartSummary from '../components/CartSummary.vue';

const cartRefreshKey = ref(0);
const refreshCart = () => {
  cartRefreshKey.value += 1;
};
</script>

