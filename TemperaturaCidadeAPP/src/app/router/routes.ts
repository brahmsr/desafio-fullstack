import HomePage from '@/modules/temperature/views/HomePage.vue';
import LoginPage from '@/modules/auth/views/AuthPage.vue';
import AppLayout from '@/shared/layout/app.layout.vue';
import type { RouteRecordRaw } from 'vue-router';
import CidadePage from '@/modules/temperature/views/CidadePage.vue';
import MapaPage from '@/modules/temperature/views/MapaPage.vue';
import HistoricoPage from '@/modules/temperature/views/HistoricoPage.vue';

export const routes: RouteRecordRaw[] = [
    {
        path: '/login',
        name: 'login',
        component: LoginPage,
    },
    {
        path: '/registrar',
        name: 'register',
        component: () => import('@/modules/auth/views/RegisterPage.vue'),
    },
    { path: '/', 
        name: 'home', 
        meta: { requiresAuth: true },
        component: AppLayout,
        children: [
            {
                path: '',
                component: HomePage,
            }
        ]
    },
    {
        path: '/cidade',
        name: 'Temperatura por cidade',
        meta: { requiresAuth: true },
        component: AppLayout,
        children: [
            {
                path: '',
                component: CidadePage,
            }
        ]
    },
    {
        path: '/mapa',
        name: 'Temperatura por mapa',
        meta: { requiresAuth: true },
        component: AppLayout,
        children: [
            {
                path: '',
                component: MapaPage,
            }
        ]
    },
    {
        path: '/historico',
        name: 'Histórico',
        meta: { requiresAuth: true },
        component: AppLayout,
        children: [
            {
                path: '',
                component: HistoricoPage,
            }
        ]
    }
];