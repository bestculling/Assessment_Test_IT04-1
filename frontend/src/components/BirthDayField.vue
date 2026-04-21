<script setup lang="ts">
defineProps<{ modelValue: string }>();

const emit = defineEmits<{ (e: 'update:modelValue', value: string): void }>();

function onInput(e: Event) {
  const target = e.target as HTMLInputElement;
  let v = target.value.replace(/\D/g, '').slice(0, 8);
  if (v.length > 4) v = `${v.slice(0, 2)}/${v.slice(2, 4)}/${v.slice(4)}`;
  else if (v.length > 2) v = `${v.slice(0, 2)}/${v.slice(2)}`;
  emit('update:modelValue', v);
}
</script>

<template>
  <input
    :value="modelValue"
    placeholder="dd/MM/yyyy"
    maxlength="10"
    class="px-2.5 py-2 text-sm border border-[#c5c5c5] rounded-sm outline-none bg-white focus:border-brand"
    @input="onInput"
  />
</template>
