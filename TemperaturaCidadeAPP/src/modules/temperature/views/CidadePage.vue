<template>
    <Title title="Busca por Cidade" sub="Visualização das condições climáticas">
    </Title>

    <div class="mt-4 gap-2 bg-white p-4 rounded-2xl shadow-md grid grid-cols-1 md:grid-cols-2">
    <input
      v-model="city"
      type="text"
      placeholder="Digite a cidade"
      class="border p-2 rounded w-full bg-white"
    />

    <select 
    name="tipo" id="" 
    v-model="unit" 
    class="border p-2 rounded bg-white">
      <option selected :value="0">Celsius</option>
      <option :value="1">Fahrenheit</option>
      <option :value="2">Kelvin</option>
    </select>

    <div class="text-end col-span-1 md:col-span-2">
    <button
      @click="handleSearch"
      class="bg-emerald-500 text-white px-4 p-3 rounded">
      Buscar
    </button>
    </div>
    </div>

    <div v-if="result" class="mt-4">
    <p><strong>Cidade:</strong> {{ result.city }}</p>
    <p><strong>Temperatura:</strong> {{ result.temperature }}° {{ result.unit }}</p>
    <p><strong>Data:</strong> {{ new Date(result.recordedAt).toLocaleString('pt-BR') }}</p>
  </div>

</template>

<script setup lang="ts">
import Title from '@/shared/components/Title.vue';
import { ref } from 'vue';
import { TemperatureService, TemperatureUnit } from '../services/TemperatureServices';
import type {TemperatureResponse} from '../services/TemperatureServices';

const city = ref('');
const unit = ref<TemperatureUnit>(TemperatureUnit.Celsius);
const result = ref<TemperatureResponse | null>(null);

const handleSearch = async () => {
  if (!city.value) return;

  try {
    const response = await TemperatureService.recordTemperatureByCity(
        { city: city.value },
        unit.value
    );

    const firstItem = response;
    result.value = firstItem ?? null; // primeiro resultado
  } catch (error) {
    console.error('Erro ao buscar temperatura:', error);
  }
};
</script>

<style scoped></style>