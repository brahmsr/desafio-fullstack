<template>
    <Title title="Histórico de Temperaturas" sub="Visualização das condições climáticas ao longo do tempo" />

    <div class="mt-4 gap-2 bg-white p-4 rounded-2xl shadow-md grid grid-cols-1 md:grid-cols-5">
        <div>
            <label class="block text-sm font-medium text-gray-700">Tipo de busca</label>
            <select v-model="searchType" class="border p-2 rounded bg-white w-full">
                <option value="city">Por cidade</option>
                <option value="coordinates">Por coordenadas</option>
            </select>
        </div>

        <template v-if="searchType === 'city'">
            <div class="col-span-1 md:col-span-3">
                <label class="block text-sm font-medium text-gray-700">Cidade</label>
                <input
                    v-model="city"
                    type="text"
                    placeholder="Ex: Cascavel"
                    class="border p-2 rounded w-full bg-white"
                />
            </div>
        </template>

        <template v-else-if="searchType === 'coordinates'">
            <div class="col-span-1 md:col-span-2">
                <label class="block text-sm font-medium text-gray-700">Latitude</label>
                <input
                    v-model="latitude"
                    type="number"
                    placeholder="Ex: -24.955"
                    class="border p-2 rounded w-full bg-white"
                />
            </div>
            <div>
                <label class="block text-sm font-medium text-gray-700">Longitude</label>
                <input
                    v-model="longitude"
                    type="number"
                    placeholder="Ex: -53.451"
                    class="border p-2 rounded w-full bg-white"
                />
            </div>
        </template>

        <div>
            <label class="block text-sm font-medium text-gray-700">Unidade</label>
            <select v-model="unit" class="border p-2 rounded bg-white w-full">
                <option :value="TemperatureUnit.Celsius">Celsius</option>
                <option :value="TemperatureUnit.Fahrenheit">Fahrenheit</option>
                <option :value="TemperatureUnit.Kelvin">Kelvin</option>
            </select>
        </div>

        <div class="col-span-1 md:col-span-5 text-end">
            <button
                @click="handleSearch"
                class="bg-emerald-500 text-white px-4 p-3 rounded"
                :disabled="isLoading"
            >
                {{ isLoading ? 'Buscando...' : 'Buscar' }}
            </button>
        </div>
    </div>

    <div v-if="items.length > 0" class="mt-4">
        <div class="overflow-x-auto rounded-2xl shadow-md">
            <table class="w-full bg-white text-sm">
                <thead class="bg-emerald-800 text-white">
                    <tr>
                        <th class="p-3 text-left">Cidade</th>
                        <th class="p-3 text-left">Latitude</th>
                        <th class="p-3 text-left">Longitude</th>
                        <th class="p-3 text-left">Temperatura</th>
                        <th class="p-3 text-left">Data</th>
                    </tr>
                </thead>
                <tbody>
                    <tr
                        v-for="item in items"
                        :key="item.id"
                        class="border-t hover:bg-gray-50"
                    >
                        <td class="p-3">{{ item.city ?? '—' }}</td>
                        <td class="p-3">{{ item.latitude ?? '—' }}</td>
                        <td class="p-3">{{ item.longitude ?? '—' }}</td>
                        <td class="p-3">{{ item.temperature }}° {{ item.unit }}</td>
                        <td class="p-3">{{ new Date(item.recordedAt).toLocaleString('pt-BR') }}</td>
                    </tr>
                </tbody>
            </table>
        </div>

        <div class="flex justify-between items-center mt-4">
            <button
                @click="changePage(page - 1)"
                :disabled="page <= 1"
                class="px-4 py-2 rounded bg-gray-200 disabled:opacity-40"
            >
                Anterior
            </button>
            <span class="text-sm text-gray-600">Página {{ page }} de {{ totalPages }}</span>
            <button
                @click="changePage(page + 1)"
                :disabled="page >= totalPages"
                class="px-4 py-2 rounded bg-gray-200 disabled:opacity-40"
            >
                Próxima
            </button>
        </div>
    </div>

    <div v-else-if="searched && !isLoading" class="mt-6 text-center text-gray-500">
        Nenhum registro encontrado.
    </div>
</template>

<script setup lang="ts">
import Title from '@/shared/components/Title.vue';
import { ref, onMounted } from 'vue';
import { TemperatureService, TemperatureUnit } from '../services/TemperatureServices';
import type { TemperatureResponse } from '../services/TemperatureServices';


const searchType = ref<'city' | 'coordinates'>('city');
const city = ref('');
const latitude = ref('');
const longitude = ref('');
const unit = ref<TemperatureUnit>(TemperatureUnit.Celsius);

const items = ref<TemperatureResponse[]>([]);
const page = ref(1);
const totalPages = ref(1);
const isLoading = ref(false);
const searched = ref(false);

const fetchHistory = async () => {
    isLoading.value = true;
    try {
        let response;
        if (searchType.value === 'city') {
            response = await TemperatureService.getHistoryTemperaturebyCity(
                city.value, page.value, 10, unit.value
            );
        } else if (searchType.value === 'coordinates') {
            response = await TemperatureService.getHistoryTemperaturebyCoordinates(
                parseFloat(latitude.value), parseFloat(longitude.value), page.value, 10, unit.value
            );
        } else {
            response = await TemperatureService.getAllHistoryTemperature(
                page.value,
                10,
                unit.value
            );
        }

        items.value = response.items;
        totalPages.value = response.totalPages;
        searched.value = true;

    } catch (error) {

        console.error('Erro ao buscar histórico:', error);

    } finally {

        isLoading.value = false;
    }
};

const handleSearch = () => {
    if (searchType.value === 'city' && !city.value) return;
    if (searchType.value === 'coordinates' && (!latitude.value || !longitude.value)) return;
    page.value = 1;
    fetchHistory();
};

const changePage = (newPage: number) => {
    page.value = newPage;
    fetchHistory();
};

onMounted(() => fetchHistory());
</script>
