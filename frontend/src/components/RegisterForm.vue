<script setup lang="ts">
import { ref } from 'vue';
import { useRouter } from 'vue-router';
import { api } from '../api.ts';

const form = ref({
  name: '',
  email: '',
  age: 18,
});
const status = ref('');
const errors = ref<string[]>([]);
const sending = ref(false);
const router = useRouter();

const validate = () => {
  const messages: string[] = [];
  if (form.value.name.trim().length < 3) {
    messages.push('Tên phải có ít nhất 3 ký tự.');
  }
  if (!/^\S+@\S+\.\S+$/.test(form.value.email)) {
    messages.push('Cần nhập email hợp lệ.');
  }
  if (form.value.age < 18 || form.value.age > 100) {
    messages.push('Tuổi phải từ 18 đến 100.');
  }
  return messages;
};

const submitForm = async () => {
  errors.value = [];
  status.value = '';

  const validation = validate();
  if (validation.length) {
    errors.value = validation;
    return;
  }

  if (sending.value) {
    return;
  }

  sending.value = true;

  try {
    const response = await api.post('/api/register', form.value);
    status.value = response.data?.message ?? 'Đăng ký thành công!';
    form.value.name = '';
    form.value.email = '';
    form.value.age = 18;
    localStorage.setItem('loggedIn', 'true');
    router.push('/suppercar');
  } catch (error) {
    const message =
      // eslint-disable-next-line @typescript-eslint/no-explicit-any
      (error as any)?.response?.data?.message ??
      'Có lỗi xảy ra, vui lòng thử lại sau.';
    status.value = message;
  } finally {
    sending.value = false;
  }
};
</script>

<template>
  <div class="form-shell">
    <p class="section-title">Form đăng ký</p>
    <p class="text-muted">Gửi thông tin để thử nghiệm với API ASP.NET Core.</p>

    <label>
      <span>Tên</span>
      <input v-model="form.name" type="text" minlength="3" required placeholder="Tên của bạn" />
    </label>

    <label>
      <span>Email</span>
      <input v-model="form.email" type="email" required placeholder="email@ví dụ.com" />
    </label>

    <label>
      <span>Tuổi</span>
      <input
        v-model.number="form.age"
        type="number"
        min="18"
        max="100"
        required
        placeholder="18"
      />
    </label>

    <button class="cta" type="button" :disabled="sending" @click="submitForm">
      <span v-if="!sending">Gửi đăng ký</span>
      <span v-else>Đang gửi…</span>
    </button>

    <p class="status" v-if="status">{{ status }}</p>
    <ul v-if="errors.length" class="text-muted">
      <li v-for="err in errors" :key="err">{{ err }}</li>
    </ul>
  </div>
</template>

