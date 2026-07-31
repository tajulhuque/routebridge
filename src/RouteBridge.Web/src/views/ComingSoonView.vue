<script setup lang="ts">
defineProps<{
  eyebrow: string
  title: string
  description: string
}>()
</script>

<template>
  <main class="page">
    <section class="coming-soon">
      <p class="eyebrow">{{ eyebrow }}</p>
      <h1>{{ title }}</h1>
      <p>{{ description }}</p>
      <RouterLink class="button button-primary" to="/">Back to dashboard</RouterLink>
    </section>
  </main>
</template>
