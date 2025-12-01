import { createRouter, createWebHistory } from 'vue-router';
import LoginView from '../views/LoginView.vue';
import SupercarView from '../views/SupercarView.vue';

const routes = [
  {
    path: '/login',
    name: 'Login',
    component: LoginView,
  },
  {
    path: '/suppercar',
    name: 'Supercar',
    component: SupercarView,
    meta: { requiresAuth: true },
  },
  {
    path: '/:catchAll(.*)',
    redirect: '/login',
  },
];

const router = createRouter({
  history: createWebHistory(),
  routes,
});

router.beforeEach((to, _from, next) => {
  const loggedIn = localStorage.getItem('loggedIn') === 'true';
  if (to.meta.requiresAuth && !loggedIn) {
    next('/login');
  } else if (to.path === '/login' && loggedIn) {
    next('/suppercar');
  } else {
    next();
  }
});

export default router;

