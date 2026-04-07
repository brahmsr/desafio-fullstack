<template>
  <div class="w-full-screen h-full-screen flex flex-col gap-6 p-6">

    <!-- Header -->
    <Title title="Temperatura global" sub="Dashboard de visualização (dados mockados)"/>

    <!-- KPI -->
    <div class="grid grid-cols-1 md:grid-cols-4 gap-4">
      <div class="bg-white rounded-xl p-4 shadow-sm">
        <p class="text-sm text-gray-500">Temperatura média</p>
        <p class="text-2xl font-semibold">{{ avgTemp }}°C</p>
      </div>

      <div class="bg-white rounded-xl p-4 shadow-sm">
        <p class="text-sm text-gray-500">Umidade</p>
        <p class="text-2xl font-semibold">{{ avgHumidity }}%</p>
      </div>

      <div class="bg-white rounded-xl p-4 shadow-sm">
        <p class="text-sm text-gray-500">Vento</p>
        <p class="text-2xl font-semibold">{{ avgWind }} km/h</p>
      </div>

      <div class="bg-white rounded-xl p-4 shadow-sm">
        <p class="text-sm text-gray-500">Condição</p>
        <p class="text-2xl font-semibold">{{ condition }}</p>
      </div>
    </div>

    <!-- Charts -->
    <div class="grid grid-cols-1 xl:grid-cols-3 gap-6 flex-1">

      <div class="bg-white rounded-xl p-4 shadow-sm">
        <h2 class="text-sm font-medium mb-2">Tendência de temperatura</h2>
        <Line :data="temperatureData" :options="options" />
      </div>

      <div class="bg-white rounded-xl p-4 shadow-sm">
        <h2 class="text-sm font-medium mb-2">Umidade por região</h2>
        <Bar :data="humidityData" :options="options" />
      </div>

      <div class="bg-white rounded-xl p-4 shadow-sm">
        <h2 class="text-sm font-medium mb-2">Condições</h2>
        <Doughnut :data="conditionData" />
      </div>

    </div>
  </div>
</template>

<script setup lang="ts">
import {
  Chart as ChartJS,
  Tooltip,
  Legend,
  LineElement,
  BarElement,
  ArcElement,
  CategoryScale,
  LinearScale,
  PointElement
} from 'chart.js'

import Title from '@/shared/components/Title.vue'

import { Line, Bar, Doughnut } from 'vue-chartjs'

ChartJS.register(
  Tooltip,
  Legend,
  LineElement,
  BarElement,
  ArcElement,
  CategoryScale,
  LinearScale,
  PointElement
)

// KPIs
const avgTemp = Math.floor(Math.random() * 21) + 10
const avgHumidity = Math.floor(Math.random() * 51) + 30
const avgWind = Math.floor(Math.random() * 51) + 10
const condition = ['Ensolarado', 'Nublado', 'Chuvoso', 'Tempestuoso'][Math.floor(Math.random() * 4)]

// Gráficos
const temperatureData = {
  labels: ['Dom', 'Seg', 'Ter', 'Qua', 'Qui', 'Sex', 'Sáb'],
  datasets: [
    {
      label: 'Temp °C',
      data: [21, 22, 23, 22, 24, 25, 22],
      borderColor: '#3b82f6',
      borderWidth: 2,
      tension: 0.4
    }
  ]
}

const humidityData = {
  labels: ['Americas', 'Europa', 'Asia', 'Africa', 'Oceania'],
  datasets: [
    {
      label: 'Humidade %',
      data: [65, 70, 75, 60, 68],
      backgroundColor: [
        '#22c55e',
        '#3b82f6',
        '#f59e0b',
        '#ef4444',
        '#8b5cf6'
      ]
    }
  ]
}

const conditionData = {
  labels: ['Ensolarado', 'Nublado', 'Chuvoso', 'Tempestuoso'],
  datasets: [
    {
      data: [40, 30, 20, 10],
      backgroundColor: [
        '#fbbf24',
        '#6b7280',
        '#3b82f6',
        '#ef4444'
      ]
    }
  ]
}

const options = {
  responsive: true,
  maintainAspectRatio: false,
  plugins: {
    legend: {
      position: 'top' as const
    }
  }
}
</script>

<style scoped>

canvas {
  width: 100% !important;
  height: 500px !important;
}
</style>