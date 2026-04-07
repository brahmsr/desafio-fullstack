<script lang="ts" setup>
import { ref } from 'vue';
import { useAuthStore } from '../stores/AuthStore';
import { useRouter } from 'vue-router';

const auth = useAuthStore();
const router = useRouter();

const email = ref('');
const password = ref('');
const error = ref<string | null>(null);

if (auth.token) {
  router.push('/');
}

const handleLogin = async () => {
  error.value = null;

  try {
    await auth.login(email.value, password.value);

    router.push('/');
  } catch (err: any) {
    error.value = err.response?.data?.message || 'Erro ao fazer login';
  }
};
</script>

<template>
  <div class="min-h-screen flex items-center justify-center bg-emerald-100">
    
    <!-- Container principal -->
    <div class="w-90% md:w-full max-w-md bg-white shadow-lg rounded-2xl p-8">
      
      <!-- Logo / Título -->
      <div class="text-center mb-6">
        <h1 class="text-2xl font-bold text-gray-800">Bem-vindo</h1>
        <p class="text-gray-500 text-sm">Entre na sua conta</p>
      </div>

      <!-- Form -->
      <form class="space-y-4" @submit.prevent="handleLogin">
        
        <!-- Email -->
        <div>
          <label class="block text-sm font-medium text-gray-700">
            Email
          </label>
          <input
            v-model="email"
            type="email"
            placeholder="seu@email.com"
            class="mt-1 w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:outline-none"
          />
        </div>

        <!-- Senha -->
        <div>
          <label class="block text-sm font-medium text-gray-700">
            Senha
          </label>
          <input
            v-model="password"
            type="password"
            placeholder="••••••••"
            class="mt-1 w-full px-4 py-2 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:outline-none"
          />
        </div>

        <p v-if="error" class="text-red-500 text-sm">
          {{ error }}
        </p>

        <!-- Botão -->
        <button
          type="submit"
          :disabled="auth.isLoading"
          class="cursor-pointer w-full bg-emerald-500 hover:bg-emerald-600 text-white py-2 rounded-lg transition"
        >
          {{ auth.isLoading ? 'Entrando...' : 'Entrar' }}
        </button>
      </form>

      <!-- Footer -->
      <p class="text-center bg-emerald-100 p-3 text-sm text-gray-500 mt-6">
        Não tem uma conta? <RouterLink to="/registrar" class="text-emerald-700 hover:underline">Registrar-se</RouterLink>
      </p>

    </div>
  </div>
</template>