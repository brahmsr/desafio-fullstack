<template>
    <div class="flex flex-col min-h-screen bg-emerald-100">
    <!-- header -->
    <header class="bg-emerald-800 text-white p-4 border-b border-emerald-400 drop-shadow-sm flex items-center justify-between">
        <h1 class="text-xl font-bold flex items-center gap-2">
        <AdjustmentsVerticalIcon class="w-6 h-6 text-white" />iTemp</h1>

        <button 
        class="sm:hidden bg-emerald-700 px-3 py-1 rounded"
        @click="open = !open"
        >
        <Bars3Icon class="w-6 h-6 text-white" />
        </button>
    </header>

    <div class="flex-1 flex">
    <!-- Sidebar -->
    <aside
  class="fixed p-4 sm:static z-20 top-0 left-0 h-screen w-64 bg-emerald-200/80 backdrop-blur-md border-r border-emerald-300 transform transition-transform duration-300 box-border"
  :class="open ? 'translate-x-0' : '-translate-x-full sm:translate-x-0'"
>
  <Menu />
</aside>
      <div v-if="open"class="fixed inset-0 bg-black/10 backdrop-blur-sm z-10 sm:hidden" v-on:click="open = false"></div>

    <main class="p-4 w-full"><RouterView /></main>   
    </div>

    <footer></footer>  

    </div>
</template>

<script lang="ts" setup>
import Menu from '@/shared/components/Menu.vue'
import { Bars3Icon, AdjustmentsVerticalIcon } from '@heroicons/vue/24/solid'
import { ref } from 'vue'

const open = ref(false)
</script>