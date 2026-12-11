<template>
    <div class="block px-2 pb-3 h-full border border-gray-200 rounded items-stretch" v-fully-visible>
        <slot></slot>
    </div>
</template>

<script setup lang="ts">
import {useFullyVisible} from '@/composables/fullyvisible.ts';
const { vFullyVisible } = useFullyVisible();
</script>