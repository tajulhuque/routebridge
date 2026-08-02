import { createRouter, createWebHistory } from 'vue-router'
import ComingSoonView from '../views/ComingSoonView.vue'
import DashboardView from '../views/DashboardView.vue'
import ShipmentCreateView from '../views/ShipmentCreateView.vue'
import ShipmentsView from '../views/ShipmentsView.vue'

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
      component: ShipmentsView,
    },
    {
      path: '/shipments/new',
      name: 'shipment-create',
      component: ShipmentCreateView,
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
