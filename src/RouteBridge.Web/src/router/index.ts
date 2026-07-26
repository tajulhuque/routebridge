import { createRouter, createWebHistory } from 'vue-router'
import ProjectSetupView from '../views/ProjectSetupView.vue'

export default createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/',
      name: 'project-setup',
      component: ProjectSetupView,
    },
  ],
})

