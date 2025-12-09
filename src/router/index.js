import { createRouter, createWebHistory } from 'vue-router'
import PublicEvents from '../views/PublicEvents.vue'
import EventDetails from '../views/EventDetails.vue'
import RegistrationStatus from '../views/RegistrationStatus.vue'
import AdminLogin from '../views/AdminLogin.vue'
import AdminPanel from '../views/AdminPanel.vue'
import storage from '../services/storage'

const routes = [
  { path: '/', name: 'Home', component: PublicEvents },
  { path: '/event/:id', name: 'EventDetails', component: EventDetails, props: true },
  { path: '/status', name: 'RegistrationStatus', component: RegistrationStatus },
  { path: '/admin/login', name: 'AdminLogin', component: AdminLogin },
  { path: '/admin', name: 'AdminPanel', component: AdminPanel }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach((to, from, next) => {
  // Protect admin area
  if (to.path.startsWith('/admin') && to.path !== '/admin/login') {
    if (!storage.isAdminAuthenticated()) {
      return next('/admin/login')
    }
  }
  next()
})

export default router
