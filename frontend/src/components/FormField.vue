<script setup lang="ts">
defineProps<{ label: string; error?: string }>();
</script>

<template>
  <div class="flex flex-col min-w-0">
    <label class="text-[13px] mb-1 text-[#444] font-medium">{{ label }}</label>
    <slot />
    <small v-if="error" class="text-err text-xs mt-0.5">{{ error }}</small>
  </div>
</template>
