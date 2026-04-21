<script setup lang="ts">
import { reactive, ref } from 'vue';
import type { FieldErrors, UserFormState } from '../types/user';
import { validate } from '../utils/validators';
import { createUser, extractErrorMessage } from '../api/userApi';
import { OCCUPATIONS } from '../data/occupations';
import FormField from './FormField.vue';
import ProfileUploadField from './ProfileUploadField.vue';
import BirthDayField from './BirthDayField.vue';
import Toast from './Toast.vue';

const initialState = (): UserFormState => ({
  firstName: '',
  lastName: '',
  email: '',
  phone: '',
  profileBase64: '',
  profileFileName: '',
  profileMimeType: '',
  birthDay: '',
  occupation: '',
  sex: '',
});

const state = reactive<UserFormState>(initialState());
const errors = ref<FieldErrors>({});
const submitted = ref(false);
const submitting = ref(false);

const toastMessage = ref('');
const toastShow = ref(false);
const toastKind = ref<'success' | 'error'>('success');

const profileUpload = ref<InstanceType<typeof ProfileUploadField> | null>(null);

const inputCls =
  'px-2.5 py-2 text-sm border border-[#c5c5c5] rounded-sm outline-none bg-white focus:border-brand';

function showErr(field: keyof FieldErrors): string | undefined {
  return submitted.value ? errors.value[field] : undefined;
}

function onProfileChange(payload: { base64: string; mimeType: string; fileName: string }) {
  state.profileBase64 = payload.base64;
  state.profileMimeType = payload.mimeType;
  state.profileFileName = payload.fileName;
}

async function onSave() {
  submitted.value = true;
  errors.value = validate(state);
  if (Object.keys(errors.value).length > 0) return;

  submitting.value = true;
  try {
    const res = await createUser(state);
    flashToast(`save data success\nId : ${res.id}`, 'success');
    resetForm();
  } catch (err) {
    flashToast(extractErrorMessage(err), 'error');
  } finally {
    submitting.value = false;
  }
}

function onClear() {
  resetForm();
}

function resetForm() {
  Object.assign(state, initialState());
  errors.value = {};
  submitted.value = false;
  profileUpload.value?.reset();
}

function flashToast(msg: string, kind: 'success' | 'error') {
  toastMessage.value = msg;
  toastKind.value = kind;
  toastShow.value = true;
  setTimeout(() => { toastShow.value = false; }, 7000);
}
</script>

<template>
  <div class="w-180 max-w-full bg-white rounded-sm shadow-[0_2px_6px_rgba(0,0,0,0.08)] overflow-hidden">
    <header class="bg-brand text-white py-2.5 px-4 font-semibold text-center tracking-wide">
      IT 04-1
    </header>

    <div class="p-6">
      <div class="grid grid-cols-1 md:grid-cols-2 gap-4 mb-3">
        <FormField label="First Name" :error="showErr('firstName')">
          <input v-model="state.firstName" type="text" :class="inputCls" />
        </FormField>
        <FormField label="Last Name" :error="showErr('lastName')">
          <input v-model="state.lastName" type="text" :class="inputCls" />
        </FormField>
      </div>

      <div class="grid grid-cols-1 md:grid-cols-2 gap-4 mb-3">
        <FormField label="Email" :error="showErr('email')">
          <input v-model="state.email" type="text" autocomplete="email" :class="inputCls" />
        </FormField>
        <FormField label="Phone" :error="showErr('phone')">
          <input
            v-model="state.phone"
            type="text"
            inputmode="numeric"
            maxlength="10"
            :class="inputCls"
          />
        </FormField>
      </div>

      <div class="grid grid-cols-1 md:grid-cols-2 gap-4 mb-3">
        <FormField label="Profile" :error="showErr('profileBase64')">
          <ProfileUploadField
            ref="profileUpload"
            :file-name="state.profileFileName"
            @change="onProfileChange"
          />
        </FormField>
        <FormField label="Birth Day" :error="showErr('birthDay')">
          <BirthDayField v-model="state.birthDay" />
        </FormField>
      </div>

      <div class="grid grid-cols-1 md:grid-cols-2 gap-4 mb-3">
        <FormField label="Occupation" :error="showErr('occupation')">
          <select v-model="state.occupation" :class="inputCls">
            <option value=""></option>
            <option v-for="o in OCCUPATIONS" :key="o" :value="o">{{ o }}</option>
          </select>
        </FormField>
        <div />
      </div>

      <div class="grid grid-cols-1 gap-4 mb-3">
        <FormField label="Sex" :error="showErr('sex')">
          <div class="flex gap-6 pt-1 text-sm">
            <label class="inline-flex gap-1.5 items-center cursor-pointer">
              <input v-model="state.sex" type="radio" value="Male" /> Male
            </label>
            <label class="inline-flex gap-1.5 items-center cursor-pointer">
              <input v-model="state.sex" type="radio" value="Female" /> Female
            </label>
          </div>
        </FormField>
      </div>

      <div class="flex justify-center gap-3 mt-4">
        <button
          class="bg-brand hover:bg-brand-dark disabled:opacity-60 disabled:cursor-not-allowed text-white text-sm font-normal px-8 py-2 min-w-24 rounded-[3px] border-0 cursor-pointer"
          :disabled="submitting"
          @click="onSave"
        >
          {{ submitting ? 'Saving...' : 'Save' }}
        </button>
        <button
          class="bg-clear hover:bg-clear-dark disabled:opacity-60 disabled:cursor-not-allowed text-white text-sm font-normal px-8 py-2 min-w-24 rounded-[3px] border-0 cursor-pointer"
          type="button"
          :disabled="submitting"
          @click="onClear"
        >
          Clear
        </button>
      </div>
    </div>

    <Toast :message="toastMessage" :show="toastShow" :kind="toastKind" />
  </div>
</template>
