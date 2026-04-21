<script setup lang="ts">
defineProps<{ message: string; show: boolean; kind?: 'success' | 'error' }>();
</script>

<template>
  <Transition name="fade">
    <div
      v-if="show"
      class="fixed top-6 right-6 py-3 px-4 rounded-md shadow-[0_4px_12px_rgba(0,0,0,0.12)] text-sm leading-snug max-w-[320px] z-[1000] whitespace-pre-line"
      :class="
        kind === 'error'
          ? 'bg-toast-error-bg text-toast-error-fg'
          : 'bg-toast-success-bg text-toast-success-fg'
      "
    >
      {{ message }}
    </div>
  </Transition>
</template>
