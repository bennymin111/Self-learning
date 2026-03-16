var $=Object.defineProperty;var b=(i,e,t)=>e in i?$(i,e,{enumerable:!0,configurable:!0,writable:!0,value:t}):i[e]=t;var c=(i,e,t)=>b(i,typeof e!="symbol"?e+"":e,t);(function(){const e=document.createElement("link").relList;if(e&&e.supports&&e.supports("modulepreload"))return;for(const s of document.querySelectorAll('link[rel="modulepreload"]'))l(s);new MutationObserver(s=>{for(const a of s)if(a.type==="childList")for(const n of a.addedNodes)n.tagName==="LINK"&&n.rel==="modulepreload"&&l(n)}).observe(document,{childList:!0,subtree:!0});function t(s){const a={};return s.integrity&&(a.integrity=s.integrity),s.referrerPolicy&&(a.referrerPolicy=s.referrerPolicy),s.crossOrigin==="use-credentials"?a.credentials="include":s.crossOrigin==="anonymous"?a.credentials="omit":a.credentials="same-origin",a}function l(s){if(s.ep)return;s.ep=!0;const a=t(s);fetch(s.href,a)}})();class L{constructor(e){this.baseUrl=e}getAll(){return fetch(`${this.baseUrl}/employees`).then(e=>{if(!e.ok)throw new Error(`HTTP ${e.status}`);return e.json()})}getDepartments(){return fetch(`${this.baseUrl}/employees/departments`).then(e=>e.json())}getByDepartment(e){return fetch(`${this.baseUrl}/employees/department/${encodeURIComponent(e)}`).then(t=>t.json())}search(e){return new Promise((t,l)=>{fetch(`${this.baseUrl}/employees/search?skill=${encodeURIComponent(e)}`).then(s=>s.json()).then(s=>t(s)).catch(s=>l(s))})}inspect(e){return fetch(`${this.baseUrl}/employees/inspect/${e}`).then(t=>t.json())}loadDashboard(){return Promise.all([this.getAll(),this.getDepartments()]).then(([e,t])=>({employees:e,departments:t}))}}class C{constructor(){c(this,"employees",[]);c(this,"filtered",[]);c(this,"activeDept","all");c(this,"activeSkill","")}load(e){return this.employees=e,this._applyFilters(),this}filterByDept(e){return this.activeDept=e,this._applyFilters(),this}filterBySkill(e){return this.activeSkill=e,this._applyFilters(),this}_applyFilters(){this.filtered=this.employees.filter(e=>{const t=this.activeDept==="all"||e.department===this.activeDept,l=!this.activeSkill||e.name.toLowerCase().includes(this.activeSkill.toLowerCase())||e.skills.some(s=>s.toLowerCase().includes(this.activeSkill.toLowerCase()));return t&&l})}}class w{constructor(e){c(this,"container");c(this,"onSelect",null);const t=document.querySelector(e);if(!t)throw new Error(`CardRenderer: "${e}" not found`);this.container=t}render(e,t=null){if(e.length===0){this.container.innerHTML=`
        <div class="empty-state">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5">
            <circle cx="11" cy="11" r="8"/><path d="m21 21-4.35-4.35"/>
          </svg>
          <p>No employees match your search.</p>
        </div>`;return}this.container.innerHTML=e.map(l=>this._buildCard(l,l.id===t)).join(""),this.container.querySelectorAll(".card").forEach(l=>{l.addEventListener("click",()=>this._handleClick(Number(l.dataset.id)))})}applyBadges(e){this.container.querySelectorAll(".card").forEach(t=>{var a;const l=Number(t.dataset.id),s=e.find(n=>n.id===l);if(s!=null&&s.badge){const n=document.createElement("span");n.className="card-badge",n.textContent=s.badge,(a=t.querySelector(".card-name"))==null||a.append(n)}})}_buildCard(e,t){const l=e.name.split(" ").map(n=>n[0]).join(""),s=e.skills.slice(0,3).map(n=>`<span class="skill-tag">${n}</span>`).join(""),a=e.skills.length>3?`<span class="skill-more">+${e.skills.length-3}</span>`:"";return`
      <div class="card ${t?"card--active":""}" data-id="${e.id}">
        <div class="card-avatar" style="background:${e.avatarColor}">${l}</div>
        <div class="card-body">
          <div class="card-name">${e.name}</div>
          <div class="card-role">${e.role}</div>
          <div class="card-dept-tag">${e.department}</div>
          <div class="card-skills">${s}${a}</div>
        </div>
      </div>`}_handleClick(e){var t;(t=this.onSelect)==null||t.call(this,e)}}class D{constructor(){c(this,"empty");c(this,"content");c(this,"selectedId",null);this.empty=document.querySelector(".detail-empty"),this.content=document.querySelector("#detail-content")}show(e,t){this.selectedId=e.id,this.empty.classList.add("hidden"),this.content.classList.remove("hidden"),this.content.innerHTML=this._build(e,t)}clear(){this.selectedId=null,this.empty.classList.remove("hidden"),this.content.classList.add("hidden")}_build(e,t){const l=e.name.split(" ").map(o=>o[0]).join(""),s=new Date(e.joinedAt).toLocaleDateString("en-ZA",{year:"numeric",month:"long",day:"numeric"}),a=e.salary.toLocaleString("en-ZA",{style:"currency",currency:"ZAR",maximumFractionDigits:0}),n=Math.floor((Date.now()-new Date(e.joinedAt).getTime())/(1e3*60*60*24*365)),g=e.skills.map(o=>`<span class="skill-tag">${o}</span>`).join(""),k=t.properties.filter(o=>!["id","avatarColor"].includes(o.name.toLowerCase())).map(o=>{const S=Array.isArray(o.value)?o.value.join(", "):String(o.value??"—");return`<tr><td>${o.name}</td><td>${S}</td></tr>`}).join("");return`
      <div class="detail-hero">
        <div class="detail-avatar" style="background:${e.avatarColor}">${l}</div>
        <div>
          <div class="detail-name">${e.name}</div>
          <div class="detail-role">${e.role}</div>
          <span class="dept-pill">${e.department}</span>
        </div>
      </div>

      <div class="detail-kpis">
        <div class="kpi"><div class="kpi-value">${n}y</div><div class="kpi-label">Tenure</div></div>
        <div class="kpi"><div class="kpi-value">${e.skills.length}</div><div class="kpi-label">Skills</div></div>
        <div class="kpi"><div class="kpi-value">${a}</div><div class="kpi-label">Salary</div></div>
      </div>

      <div class="detail-section">
        <h4>Skills</h4>
        <div class="skill-list">${g}</div>
      </div>

      <div class="detail-section">
        <h4>Info</h4>
        <table class="info-table">
          <tr><td>Joined</td><td>${s}</td></tr>
          ${k}
        </table>
      </div>`}}const p=new L("/api"),r=new C,m=new w("#card-grid"),h=new D,y=document.querySelector("#search-input"),v=document.querySelector("#dept-bar"),A=document.querySelector("#result-count"),j=document.querySelector("#loading"),q=document.querySelector("#stat-total"),E=document.querySelector("#stat-depts"),T=document.querySelector("#stat-avg-salary");function u(i){j.style.display=i?"flex":"none"}function d(){m.render(r.filtered,h.selectedId),A.textContent=`${r.filtered.length} of ${r.employees.length}`}function B(i,e){const t=i.reduce((l,s)=>l+s.salary,0)/(i.length||1);q.textContent=String(i.length),E.textContent=String(e),T.textContent=t.toLocaleString("en-ZA",{style:"currency",currency:"ZAR",maximumFractionDigits:0})}m.onSelect=i=>{const e=r.employees.find(t=>t.id===i);e&&(u(!0),p.inspect(i).then(t=>{h.show(e,t),d()}).finally(()=>u(!1)))};let f;y.addEventListener("input",()=>{clearTimeout(f),f=setTimeout(()=>{const i=y.value.trim();if(!i){r.filterBySkill(""),h.clear(),d();return}p.search(i).then(e=>{const t=e.results.map(l=>{var s,a;return{id:l.id,name:l.name,department:l.department,role:l.role,avatarColor:l.avatarColor,skills:l.matchedSkills,salary:((s=r.employees.find(n=>n.id===l.id))==null?void 0:s.salary)??0,joinedAt:((a=r.employees.find(n=>n.id===l.id))==null?void 0:a.joinedAt)??""}});r.load(t),h.clear(),d(),m.applyBadges(e.results)}).catch(()=>{r.filterBySkill(i),d()})},300)});function x(i){const e=["all",...i];v.innerHTML=e.map(t=>`<button class="dept-btn ${t==="all"?"active":""}" data-dept="${t}">${t==="all"?"All":t}</button>`).join(""),v.querySelectorAll(".dept-btn").forEach(t=>{t.addEventListener("click",()=>{v.querySelectorAll(".dept-btn").forEach(s=>s.classList.remove("active")),t.classList.add("active"),y.value="";const l=t.dataset.dept??"all";if(h.clear(),l==="all"){r.load(r.employees).filterByDept("all"),d();return}u(!0),p.getByDepartment(l).then(s=>{r.load(s).filterByDept(l),d()}).finally(()=>u(!1))})})}u(!0);p.loadDashboard().then(({employees:i,departments:e})=>{r.load(i),x(e),B(i,e.length),d()}).finally(()=>u(!1));
