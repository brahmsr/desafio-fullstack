<script setup lang="ts">
import { HomeIcon, BuildingOfficeIcon, MapIcon, UserIcon } from '@heroicons/vue/24/solid';
import type { Component } from 'vue';

interface MenuItemProps {
    label: string;
    to: string;
    icon: Component;
}

defineProps<MenuItemProps>();
</script>

<template>
    <RouterLink
        :to="to"
        class="flex px-4 py-2 rounded hover:bg-emerald-300 transition-colors duration-200"
        active-class="bg-emerald-400 font-semibold"
    >
        <component :is="icon" class="w-5 h-5" />
        {{ label }}
    </RouterLink>
</template>