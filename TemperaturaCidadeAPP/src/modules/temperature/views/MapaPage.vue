<template>
    <Title title="Busca por Cidade" sub="Visualização das condições climáticas">
    </Title>

    <div class="mt-4 gap-2 bg-white p-4 rounded-2xl shadow-md grid grid-cols-1 md:grid-cols-5">
    <div class="col-span-1 md:col-span-2">
    <label for="latitude" class="block text-sm font-medium text-gray-700 self-center">Latitude</label>
    <input
      v-model="latitude"
      type="number"
      min="-90"
      max="90"
      placeholder="Digite a latitude"
      class="border p-2 rounded w-full bg-white"
    />
    </div>

    <div class="col-span-1 md:col-span-2">
    <label for="longitude" class="block text-sm font-medium text-gray-700 self-center">Longitude</label>
    <input
      v-model="longitude"
      type="number"
      placeholder="Digite a longitude"
      min="-180"
      max="180"
      class="border p-2 rounded w-full bg-white"
    />
    </div>

    <div>
    <label for="tipo" class="block text-sm font-medium text-gray-700 items-center self-center">Unidade</label>
    <select 
    name="tipo" id="" 
    v-model="unit" 
    class="border p-2 rounded bg-white w-full">
      <option selected :value="0">Celsius</option>
      <option :value="1">Fahrenheit</option>
      <option :value="2">Kelvin</option>
    </select>
    </div>

    <div class="mt-3 md:mt-0 self-center text-end col-span-1 md:col-span-5">
    <button
      @click="handleSearch"
      class="bg-emerald-500 text-white px-4 rounded p-3"
    >
      Buscar
    </button>
    </div>
    </div>

    <MapPicker @select="handleMapClick" class="mt-4" />

    <div v-if="result" class="mt-4">
    <p><strong>Latitude:</strong> {{ result.latitude }}</p>
    <p><strong>Longitude:</strong> {{ result.longitude }}</p>
    <p><strong>Temperatura:</strong> {{ result.temperature }}° {{ result.unit }}</p>
    <p><strong>Data:</strong> {{ new Date(result.recordedAt).toLocaleString('pt-BR') }}</p>
  </div>

</template>

<script setup lang="ts">
import Title from '@/shared/components/Title.vue';
import { ref } from 'vue';
import { TemperatureService, TemperatureUnit } from '../services/TemperatureServices';
import type {TemperatureResponse} from '../services/TemperatureServices';

const latitude = ref('');
const longitude = ref('');
const unit = ref<TemperatureUnit>(TemperatureUnit.Celsius);
const result = ref<TemperatureResponse | null>(null);

const handleSearch = async () => {
  if (!latitude.value || !longitude.value) return;

  try {
    const response = await TemperatureService.recordTemperatureByLatLong(
        { latitude: parseFloat(latitude.value), longitude: parseFloat(longitude.value) },
        unit.value
    );

    const firstItem = response;
    result.value = firstItem ?? null; // primeiro resultado
  } catch (error) {
    console.error('Erro ao buscar temperatura:', error);
  }
};

import MapPicker from '@/shared/components/MapViewer.vue';

function handleMapClick(coords: { lat: number; lng: number }) {
  latitude.value = coords.lat.toString();
  longitude.value = coords.lng.toString();
}
</script>

<style scoped></style>