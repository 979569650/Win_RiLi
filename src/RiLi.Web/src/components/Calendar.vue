<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted, watch } from 'vue'
import DetailContent from './DetailContent.vue'
// @ts-ignore
import { Solar, Lunar, HolidayUtil } from 'lunar-javascript'
import dayjs from 'dayjs'

// --- State ---
const now = ref(dayjs())
const currentViewDate = ref(dayjs())
const selectedDate = ref(dayjs()) // 默认选中今天
const currentTimeStr = ref('')
const customHolidays = ref<Record<string, any>>({})
const showDetailModal = ref(false)
const loadedYears = new Set<number>()

// --- Timer for Clock ---
let timer: number | undefined
const updateTime = () => {
  currentTimeStr.value = dayjs().format('HH:mm:ss')
  if (now.value.minute() !== dayjs().minute()) {
    now.value = dayjs()
  }
}

// --- Holiday Loading Logic ---
const fetchHolidays = async (year: number) => {
  if (loadedYears.has(year)) return
  loadedYears.add(year) // Mark as loading/loaded to prevent duplicate requests

  console.log(`Fetching holidays for ${year}...`)

  // Strategy: Try Remote (NateScarlet/holiday-cn)
  try {
    // 1. Try Remote Source (jsDelivr CDN)
    const remoteUrl = `https://cdn.jsdelivr.net/gh/NateScarlet/holiday-cn@master/${year}.json`
    const resp = await fetch(remoteUrl)
    if (resp.ok) {
      const data = await resp.json()
      if (data.days && Array.isArray(data.days)) {
        data.days.forEach((item: any) => {
          const dateKey = item.date
          customHolidays.value[dateKey] = {
            name: item.name,
            date: item.date,
            type: item.isOffDay ? 'holiday' : 'work', // Adapter: isOffDay -> type
            description: ''
          }
        })
        console.log(`Loaded remote holidays for ${year}`)
        return
      }
    }
  } catch (e) {
    console.warn(`Remote holiday fetch failed for ${year}`, e)
  }
}

// Watch year changes to load data on demand
watch(() => currentViewDate.value.year(), (newYear) => {
  fetchHolidays(newYear)
})

onMounted(async () => {
  updateTime()
  timer = setInterval(updateTime, 1000)

  // Load holidays for current view year
  await fetchHolidays(currentViewDate.value.year())
})

onUnmounted(() => {
  if (timer) clearInterval(timer)
})

// --- Navigation ---
const goPrevMonth = () => {
  currentViewDate.value = currentViewDate.value.subtract(1, 'month')
}
const goNextMonth = () => {
  currentViewDate.value = currentViewDate.value.add(1, 'month')
}
const goToday = () => {
  const n = dayjs()
  currentViewDate.value = n
  selectedDate.value = n
}

const selectDate = (cell: DayCell) => {
  selectedDate.value = cell.date
  if (!cell.isCurrentMonth) {
    currentViewDate.value = cell.date
  }
  // 如果是小屏，打开弹窗
  if (window.innerWidth < 768) {
    showDetailModal.value = true
  }
}

const closeDetailModal = () => {
  showDetailModal.value = false
}

// --- Data Computation ---
const weekDays = ['一', '二', '三', '四', '五', '六', '日']

interface DayCell {
  date: dayjs.Dayjs
  isCurrentMonth: boolean
  isToday: boolean
  isWeekend: boolean
  lunarDay: string
  lunarMonth: string
  festival: string
  solarTerm: string
  badgeType: 'work' | 'holiday' | null
}

const calendarDays = computed<DayCell[]>(() => {
  const startOfMonth = currentViewDate.value.startOf('month')
  let startDayOfWeek = startOfMonth.day()
  let adjustedStartDayOfWeek = startDayOfWeek === 0 ? 7 : startDayOfWeek
  const daysToSubtract = adjustedStartDayOfWeek - 1
  const startGrid = startOfMonth.subtract(daysToSubtract, 'day')

  const cells: DayCell[] = []
  for (let i = 0; i < 42; i++) {
    const d = startGrid.add(i, 'day')
    const solar = Solar.fromDate(d.toDate())
    const lunar = Lunar.fromDate(d.toDate())

    const dateKey = d.format('YYYY-MM-DD')
    const customEntry = customHolidays.value[dateKey]

    let badgeType: 'work' | 'holiday' | null = null

    if (customEntry) {
      badgeType = customEntry.type === 'work' ? 'work' : 'holiday'
    } else {
      const holidayObj = HolidayUtil.getHoliday(d.year(), d.month() + 1, d.date())
      if (holidayObj) {
        badgeType = holidayObj.isWork() ? 'work' : 'holiday'
      }
    }

    let lunarText = lunar.getDayInChinese()
    let festival = ''

    const festivals = lunar.getFestivals()
    const solarFestivals = solar.getFestivals()

    if (festivals.length > 0) festival = festivals[0]
    else if (solarFestivals.length > 0) festival = solarFestivals[0]

    if (festival === '元旦节') festival = '元旦'
    if (festival === '国庆节') festival = '国庆'
    if (festival === '劳动节') festival = '劳动'

    const solarTerm = lunar.getJieQi()

    if (lunar.getDay() === 1) {
      lunarText = lunar.getMonthInChinese() + '月'
    }

    cells.push({
      date: d,
      isCurrentMonth: d.month() === currentViewDate.value.month(),
      isToday: d.isSame(now.value, 'day'),
      isWeekend: d.day() === 0 || d.day() === 6,
      lunarDay: lunarText,
      lunarMonth: lunar.getMonthInChinese() + '月',
      festival: festival,
      solarTerm: solarTerm,
      badgeType: badgeType
    })
  }
  return cells
})

const yearMonthStr = computed(() => {
  return currentViewDate.value.format('YYYY年 M月')
})

const getBottomRightText = (cell: DayCell) => {
  if (cell.festival) return cell.festival
  if (cell.solarTerm) return cell.solarTerm
  return cell.lunarDay
}

// --- Detail Panel Data ---
const selectedDetail = computed(() => {
  const d = selectedDate.value
  const lunar = Lunar.fromDate(d.toDate())
  const solar = Solar.fromDate(d.toDate())

  // Custom holiday info
  const dateKey = d.format('YYYY-MM-DD')
  const customEntry = customHolidays.value[dateKey]
  let holidayName = ''
  if (customEntry) holidayName = customEntry.name
  else {
    const h = HolidayUtil.getHoliday(d.year(), d.month() + 1, d.date())
    if (h) holidayName = h.getName()
  }

  // Festivals
  const festivals = [...lunar.getFestivals(), ...solar.getFestivals()]

  return {
    date: d.date(),
    dayStr: d.format('YYYY年MM月DD日'),
    weekDay: '星期' + weekDays[d.day() === 0 ? 6 : d.day() - 1],
    lunarStr: `${lunar.getMonthInChinese()}月${lunar.getDayInChinese()}`,
    ganZhiYear: lunar.getYearInGanZhi(),
    shengXiao: lunar.getYearShengXiao(),
    ganZhiMonth: lunar.getMonthInGanZhi(),
    ganZhiDay: lunar.getDayInGanZhi(),
    yi: lunar.getDayYi(),
    ji: lunar.getDayJi(),
    solarTerm: lunar.getJieQi(),
    festivals: festivals,
    holidayName: holidayName,
    isToday: d.isSame(now.value, 'day')
  }
})

</script>

<template>
  <div class="flex h-full w-full select-none flex-col md:flex-row relative">
    <!-- Main Calendar Area -->
    <div class="flex-1 flex flex-col bg-white p-2 sm:p-4 h-full overflow-hidden">
      <!-- Header -->
      <div class="flex justify-between items-center mb-2 px-2 shrink-0">
        <div>
          <div class="text-3xl font-light text-gray-800">{{ currentTimeStr }}</div>
          <div class="text-lg text-win-blue font-medium">{{ yearMonthStr }}</div>
        </div>

        <div class="flex items-center gap-1">
          <button @click="goPrevMonth" class="p-2 rounded-full hover:bg-gray-100 text-gray-600 transition-colors"
            title="上个月">
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 19l-7-7 7-7"></path>
            </svg>
          </button>
          <button @click="goToday"
            class="px-3 py-1 text-sm font-medium text-win-blue bg-blue-50 hover:bg-blue-100 rounded-lg transition-colors">
            今天
          </button>
          <button @click="goNextMonth" class="p-2 rounded-full hover:bg-gray-100 text-gray-600 transition-colors"
            title="下个月">
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5l7 7-7 7"></path>
            </svg>
          </button>
        </div>
      </div>

      <!-- Week Header -->
      <div class="grid grid-cols-7 mb-1 shrink-0">
        <div v-for="day in weekDays" :key="day" class="text-center text-xs font-medium text-gray-400 py-1">
          {{ day }}
        </div>
      </div>

      <!-- Grid -->
      <div class="grid grid-cols-7 grid-rows-6 flex-1 gap-1 min-h-0">
        <div v-for="(cell, index) in calendarDays" :key="index" @click="selectDate(cell)"
          class="relative flex flex-col justify-center items-center p-1 rounded-lg cursor-pointer transition-all duration-200 border border-transparent group"
          :class="[
            !cell.isCurrentMonth ? 'opacity-30' : 'opacity-100',
            cell.date.isSame(selectedDate, 'day')
              ? 'bg-win-blue text-white shadow-md'
              : 'hover:bg-gray-50'
          ]">
          <!-- Badge -->
          <div v-if="cell.badgeType" class="absolute top-0.5 right-0.5">
            <span class="text-[9px] px-1 rounded-sm font-medium leading-none" :class="[
              cell.date.isSame(selectedDate, 'day')
                ? 'text-white/80'
                : (cell.badgeType === 'holiday' ? 'text-red-500' : 'text-gray-400')
            ]">
              {{ cell.badgeType === 'holiday' ? '休' : '班' }}
            </span>
          </div>

          <!-- Date Number -->
          <div class="text-lg font-medium leading-none mb-0.5" :class="{
            'text-win-blue font-bold': cell.isToday && !cell.date.isSame(selectedDate, 'day')
          }">
            {{ cell.date.date() }}
          </div>

          <!-- Lunar Text -->
          <div class="text-[10px] truncate w-full text-center leading-none" :class="[
            cell.date.isSame(selectedDate, 'day') ? 'text-blue-100' :
              (cell.festival || cell.solarTerm ? 'text-win-blue' : 'text-gray-400')
          ]">
            {{ getBottomRightText(cell) }}
          </div>

          <!-- Today Dot (optional, if not selected) -->
          <div v-if="cell.isToday && !cell.date.isSame(selectedDate, 'day')"
            class="absolute bottom-1 left-1/2 -translate-x-1/2 w-1 h-1 rounded-full bg-win-blue"></div>
        </div>
      </div>
    </div>

    <!-- Detail Panel (Desktop Sidebar) -->
    <div class="hidden md:flex w-80 bg-gray-50 border-l border-gray-100 p-6 flex-col gap-6 overflow-y-auto">
      <DetailContent :detail="selectedDetail" />
    </div>

    <!-- Detail Modal (Mobile/Small Window Overlay) -->
    <div v-if="showDetailModal"
      class="absolute inset-0 z-50 flex items-end sm:items-center justify-center bg-black/20 backdrop-blur-sm md:hidden"
      @click.self="closeDetailModal">
      <div
        class="bg-white w-full sm:w-80 p-6 rounded-t-2xl sm:rounded-2xl shadow-2xl animate-in slide-in-from-bottom-10 fade-in duration-200">
        <div class="flex justify-end mb-2">
          <button @click="closeDetailModal" class="p-1 rounded-full hover:bg-gray-100 text-gray-400">
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path>
            </svg>
          </button>
        </div>
        <DetailContent :detail="selectedDetail" />
      </div>
    </div>

  </div>
</template>

<style scoped>
/* No extra styles needed, using Tailwind */
</style>
