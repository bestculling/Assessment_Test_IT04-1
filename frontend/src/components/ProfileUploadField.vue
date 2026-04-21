<script setup lang="ts">
import { ref } from 'vue';
import { fileToBase64 } from '../utils/fileToBase64';

defineProps<{ fileName: string }>();

const emit = defineEmits<{
  (e: 'change', payload: { base64: string; mimeType: string; fileName: string }): void;
}>();

const fileInput = ref<HTMLInputElement | null>(null);

async function onBrowse(e: Event) {
  const target = e.target as HTMLInputElement;
  const file = target.files?.[0];
  if (!file) return;
  const { base64, mimeType } = await fileToBase64(file);
  emit('change', { base64, mimeType, fileName: file.name });
}

defineExpose({
  reset() {
    if (fileInput.value) fileInput.value.value = '';
  },
});
</script>

<template>
  <div class="flex">
    <input
      class="flex-1 min-w-0 px-2.5 py-2 text-sm border border-[#c5c5c5] border-r-0 rounded-sm rounded-r-none bg-white outline-none"
      type="text"
      :value="fileName"
      readonly
    />
    <button
      type="button"
      class="bg-browse hover:bg-browse-dark text-white border border-browse px-4.5 cursor-pointer rounded-sm rounded-l-none"
      @click="fileInput?.click()"
    >
      Browse
    </button>
    <input
      ref="fileInput"
      type="file"
      accept="image/*"
      class="hidden"
      @change="onBrowse"
    />
  </div>
</template>
