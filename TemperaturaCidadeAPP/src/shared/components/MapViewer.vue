<template>
  <div ref="mapContainer" class="w-full h-96 rounded-2xl"></div>
</template>

<script setup lang="ts">
import 'leaflet/dist/leaflet.css';
import { onMounted, ref } from 'vue';
import L from 'leaflet';

const emit = defineEmits<{
  (e: 'select', coords: { lat: number; lng: number }): void;
}>();

const mapContainer = ref<HTMLDivElement | null>(null);

onMounted(() => {
  const map = L.map(mapContainer.value!).setView([-24.955051, -53.451325], 12); // Cascavel

  L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
    attribution: '&copy; OpenStreetMap'
  }).addTo(map);

  let marker: L.Marker;

  map.on('click', (e: any) => {
    const { lat, lng } = e.latlng;

    if (marker) {
      marker.setLatLng(e.latlng);
    } else {
      marker = L.marker(e.latlng).addTo(map);
    }

    emit('select', { lat, lng });
  });
});
</script>