import { createRouter, createWebHistory } from 'vue-router';

import { useAuthStore } from '../store/auth';

import LoginPage from '../views/LoginPage.vue';
import MainLayout from '../layouts/MainLayout.vue';

import OverviewPage from '../views/dashboard/OverviewPage.vue';
import Dashboard1Page from '../views/dashboard/Dashboard1Page.vue';
import Dashboard2Page from '../views/dashboard/Dashboard2Page.vue';
import Dashboard3Page from '../views/dashboard/Dashboard3Page.vue';

import SensorEventsPage from '../views/sensors/SensorEventsPage.vue';
import SensorManagePage from '../views/sensors/SensorManagePage.vue';
import SensorMonitorPage from '../views/sensors/SensorMonitorPage.vue';
import SensorAlertPage from '../views/sensors/SensorAlertPage.vue';

import ReportPage from '../views/report/ReportPage.vue';
import ReportIndexRedirectPage from '../views/report/ReportIndexRedirectPage.vue';

import UserRegisterPage from '../views/users/UserRegisterPage.vue';
import UserEditPage from '../views/users/UserEditPage.vue';

import SelfServiceEventsPage from '../views/self-service/SelfServiceEventsPage.vue';
import SelfServicePackagePage from '../views/self-service/SelfServicePackagePage.vue';
import SelfServiceRackPage from '../views/self-service/SelfServiceRackPage.vue';

import SettingsGeneralPage from '../views/settings/SettingsGeneralPage.vue';

import NotFound from '../views/NotFound.vue';

const routes = [
  {
    path: '/',
    redirect: '/dashboard',
  },
  {
    path: '/login',
    name: 'login',
    component: LoginPage,
    meta: { requiresAuth: false },
  },
  {
    path: '/dashboard',
    component: MainLayout,
    meta: { requiresAuth: true },
    children: [
      { path: '', redirect: '/dashboard/overview' },
      { path: 'overview', name: 'dashboard-overview', component: OverviewPage },
      { path: '1', name: 'dashboard-1', component: Dashboard1Page },
      { path: '2', name: 'dashboard-2', component: Dashboard2Page },
      { path: '3', name: 'dashboard-3', component: Dashboard3Page },
    ],
  },
  {
    path: '/sensors',
    component: MainLayout,
    meta: { requiresAuth: true },
    children: [
      { path: '', redirect: '/sensors/events' },
      { path: 'events', name: 'sensors-events', component: SensorEventsPage },
      { path: 'manage', name: 'sensors-manage', component: SensorManagePage },
      {
        path: 'manage/monitor/:id',
        name: 'sensors-manage-monitor',
        props: true,
        component: SensorMonitorPage,
      },
      { path: 'alert', name: 'sensors-alert', component: SensorAlertPage },
    ],
  },
  {
    path: '/report',
    component: MainLayout,
    children: [
      { path: '', name: 'report-index', component: ReportIndexRedirectPage },
      { path: ':id', name: 'report-detail', component: ReportPage },
    ],
  },
  {
    path: '/users',
    component: MainLayout,
    meta: { requiresAuth: true },
    children: [
      { path: '', redirect: '/users/register' },
      { path: 'register', name: 'users-register', component: UserRegisterPage },
      { path: 'edit', name: 'users-edit', component: UserEditPage },
    ],
  },
  {
    path: '/self-service',
    component: MainLayout,
    meta: { requiresAuth: true },
    children: [
      { path: '', redirect: '/self-service/events' },
      {
        path: 'events',
        name: 'self-service-events',
        component: SelfServiceEventsPage,
      },
      {
        path: 'package',
        name: 'self-service-package',
        component: SelfServicePackagePage,
      },
      {
        path: 'rack',
        name: 'self-service-rack',
        component: SelfServiceRackPage,
      },
    ],
  },
  {
    path: '/settings',
    component: MainLayout,
    meta: { requiresAuth: true },
    children: [
      { path: '', redirect: '/settings/general' },
      {
        path: 'general',
        name: 'settings-general',
        component: SettingsGeneralPage,
      },
    ],
  },
  {
    path: '/:pathMatch(.*)*',
    redirect: '/not-found',
  },
  {
    path: '/not-found',
    component: NotFound,
  },
];

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes,
});

router.beforeEach((to, from, next) => {
  const auth = useAuthStore();

  if (to.meta.requiresAuth && !auth.isAuthenticated) {
    alert('Please Login!');
    if (to.path !== '/login') return next('/login');
  }

  next();
});

export default router;
