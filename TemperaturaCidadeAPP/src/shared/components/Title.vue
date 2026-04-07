<template>
    <div>
        <h1 class="font-bold text-2xl text-emerald-800">
            {{ props.title }}
        </h1>
        <h2 class="text-md text-emerald-700">
            {{ props.sub }}
        </h2>
    </div>
</template>

<script setup lang="ts">
interface TitleProps {
    title: string;
    sub?: string
}

const props = defineProps<TitleProps>();
</script>