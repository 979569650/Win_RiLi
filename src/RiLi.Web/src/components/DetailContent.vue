<script setup lang="ts">
import { PropType } from 'vue'

defineProps({
  detail: {
    type: Object as PropType<any>,
    required: true
  }
})
</script>

<template>
  <div class="flex flex-col gap-6">
    <!-- Header: Date and Week -->
    <div>
      <div class="flex items-baseline gap-3 mb-1">
        <span class="text-6xl font-light text-win-blue tracking-tighter">{{ detail.date }}</span>
        <div class="flex flex-col">
          <span class="text-lg font-medium text-gray-800">{{ detail.weekDay }}</span>
          <span class="text-sm text-gray-500">{{ detail.dayStr }}</span>
        </div>
      </div>
      <!-- Badges: Holiday/Work/Today -->
      <div class="flex gap-2 mt-2">
        <span v-if="detail.isToday" class="px-2 py-0.5 text-xs font-medium text-blue-600 bg-blue-50 rounded">今天</span>
        <span v-if="detail.holidayName" class="px-2 py-0.5 text-xs font-medium text-red-600 bg-red-50 rounded">
          {{ detail.holidayName }}
        </span>
      </div>
    </div>

    <!-- Lunar Info -->
    <div class="space-y-4">
      <!-- Main Lunar Date -->
      <div class="pb-4 border-b border-gray-100">
        <div class="text-xl font-medium text-gray-800 mb-1">
          农历{{ detail.lunarStr }}
        </div>
        <div class="text-sm text-gray-500 flex gap-2">
          <span>{{ detail.ganZhiYear }}年</span>
          <span>{{ detail.shengXiao }}年</span>
          <span>{{ detail.ganZhiMonth }}月</span>
          <span>{{ detail.ganZhiDay }}日</span>
        </div>
      </div>

      <!-- Yi/Ji (Suitable/Unsuitable) -->
      <div class="grid grid-cols-2 gap-4">
        <div>
          <div class="flex items-center gap-2 mb-2">
            <div class="w-6 h-6 rounded-full bg-green-50 flex items-center justify-center text-green-600 text-xs font-bold">宜</div>
          </div>
          <div class="text-sm text-gray-600 leading-relaxed">
            <template v-if="detail.yi && detail.yi.length">
               {{ detail.yi.slice(0, 5).join('、') }}{{ detail.yi.length > 5 ? '...' : '' }}
            </template>
            <span v-else class="text-gray-400">无</span>
          </div>
        </div>
        <div>
           <div class="flex items-center gap-2 mb-2">
            <div class="w-6 h-6 rounded-full bg-red-50 flex items-center justify-center text-red-600 text-xs font-bold">忌</div>
          </div>
          <div class="text-sm text-gray-600 leading-relaxed">
             <template v-if="detail.ji && detail.ji.length">
               {{ detail.ji.slice(0, 5).join('、') }}{{ detail.ji.length > 5 ? '...' : '' }}
            </template>
            <span v-else class="text-gray-400">无</span>
          </div>
        </div>
      </div>

      <!-- Festivals & Solar Terms -->
      <div v-if="(detail.festivals && detail.festivals.length) || detail.solarTerm" class="pt-4 border-t border-gray-100">
         <div class="flex flex-wrap gap-2">
           <span v-if="detail.solarTerm" class="px-2 py-1 text-xs text-green-700 bg-green-50 rounded-md border border-green-100">
             {{ detail.solarTerm }}
           </span>
           <span v-for="f in detail.festivals" :key="f" class="px-2 py-1 text-xs text-purple-700 bg-purple-50 rounded-md border border-purple-100">
             {{ f }}
           </span>
         </div>
      </div>
    </div>
  </div>
</template>
