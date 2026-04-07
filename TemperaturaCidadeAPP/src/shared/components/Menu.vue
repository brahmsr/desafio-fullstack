<script setup lang="ts">
import { HomeIcon, BuildingOfficeIcon, MapIcon, UserIcon, ClockIcon } from '@heroicons/vue/24/solid';
import MenuItem from './MenuItem.vue';
import { useAuthStore } from '@/modules/auth/stores/AuthStore';
import { useRouter } from 'vue-router';
const auth = useAuthStore();
const router = useRouter();

const handleLogout = () => {
  auth.logout();
  router.push('/login');
};

</script>

<template>
    <nav class="text-emerald-800">
        <ul class="flex flex-col gap-1">
            <li><MenuItem :to="'/'" :icon="HomeIcon" label="Home"</MenuItem></li>
            <li><MenuItem :to="'/cidade'" :icon="BuildingOfficeIcon" label="Cidade"</MenuItem></li>
            <li><MenuItem :to="'/mapa'" :icon="MapIcon" label="Mapa"</MenuItem></li>
            <li><MenuItem :to="'/historico'" :icon="ClockIcon" label="Histórico"</MenuItem></li>
            <li><button @click="handleLogout" class="w-full text-left">
                <MenuItem :to="'/login'" :icon="UserIcon" label="Sair"</MenuItem>
            </button></li>
        </ul>
    </nav>
</template>


<style scoped>
</style>