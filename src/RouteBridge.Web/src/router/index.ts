import { createRouter, createWebHistory } from 'vue-router'
import ComingSoonView from '../views/ComingSoonView.vue'
import DashboardView from '../views/DashboardView.vue'

export default createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/',
      name: 'dashboard',
      component: DashboardView,
    },
    {
      path: '/shipments',
      name: 'shipments',
      component: ComingSoonView,
      props: {
        eyebrow: 'Phase 6',
        title: 'Shipment workspace',
        description: 'Search, filtering, pagination, and shipment creation screens arrive in the next phase.',
      },
    },
    {
      path: '/carriers',
      name: 'carriers',
      component: ComingSoonView,
      props: {
        eyebrow: 'Phase 7',
        title: 'Carrier desk',
        description: 'Carrier eligibility, tendering, and assignment workflows are coming next.',
      },
    },
    {
      path: '/billing',
      name: 'billing',
      component: ComingSoonView,
      props: {
        eyebrow: 'Phase 9',
        title: 'Billing queue',
        description: 'Documents, proof of delivery, charges, and invoicing will live here.',
      },
    },
  ],
})
