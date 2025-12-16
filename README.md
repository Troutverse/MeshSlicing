# Unity VR 메시 슬라이싱 시스템

실시간 메시 절단 시스템

## 🎯 개요

이 프로젝트는 VR 환경을 위해 설계된 정교한 메시 슬라이싱 알고리즘을 구현합니다. Meta Quest 3에 최적화되어 있으며, 사용자가 카타나를 이용해 3D 오브젝트를 실시간으로 절단할 수 있고, 자동으로 Cap Mesh를 생성하며 물리 기반 오브젝트 분리를 지원합니다.

## ✨ 주요 기능

- **실시간 메시 슬라이싱**: VR 컨트롤러로 3D 메시를 동적으로 절단
- **자동 Cap Mesh 생성**: Arc-Length 기반 삼각화를 사용한 절단면 자동 생성
- **VR 최적화**: Meta Quest 2/3에서 72+ FPS 유지
- **충돌 감지**: 정밀한 엣지-블레이드 교차 감지
- **다양한 슬라이싱 알고리즘**: Point Cloud, Ear Clipping, Fan Triangulation, Arc-Length 방식 구현

## 🛠️ 기술 스택

- **엔진**: Unity 2021.3+
- **언어**: C#
- **VR SDK**: Oculus Interaction SDK
- **물리**: Rigidbody
- **타겟 플랫폼**: Meta Quest 2/3

## 📋 요구사항

- Unity 2021.3 이상
- Meta Quest 2 또는 Quest 3
- Oculus Integration SDK
- Windows 10/11 (개발용)

## 🚀 시작하기

### 설치

1. 레포지토리 클론:
```bash
git clone https://github.com/Troutverse/MeshSlicing.git
cd MeshSlicing
```

2. Unity Hub에서 프로젝트 열기

3. Unity Asset Store에서 Oculus Integration 패키지 임포트

4. Quest용 XR 설정:
   - Edit > Project Settings > XR Plug-in Management
   - Oculus 활성화

### 데모 실행

1. Link Cable 또는 Air Link로 Meta Quest 헤드셋 연결
2. `Assets/Scenes/`에서 메인 씬 열기
3. Unity Editor에서 Play 버튼 누르거나 Quest에 빌드 및 배포

## 🎮 사용법

1. **카타나 잡기**: VR 컨트롤러로 카타나 집기(미완성)
2. **오브젝트 절단**: 오브젝트를 향해 칼날을 휘둘러 절단
3. **물리 상호작용**: 절단된 조각들이 실감나는 물리로 분리되어 떨어짐

## 🔬 알고리즘 상세

### Cap Mesh 생성

프로젝트는 Cap Mesh 생성을 위한 여러 접근 방식을 탐구했습니다:

1. **Point Cloud 방식** ❌ (실패)
   - 직접 정점 투영
   - 문제: 신뢰할 수 없는 삼각화

2. **Ear Clipping** ❌ (실패)
   - 전통적인 폴리곤 삼각화
   - 문제: 복잡한 절단면에서 퇴화 삼각형 발생

3. **Fan Triangulation** ⚠️ (부분 성공)
   - 중심 기반 삼각형 팬
   - 문제: 비볼록 폴리곤에서 아티팩트 발생

4. **Arc-Length 기반** ✅ (최종 솔루션)
   - 절단 경계를 따라 호 길이로 정점 정렬
   - 복잡한 절단 패턴에 대해 안정적인 삼각화
   - 오목 폴리곤을 안정적으로 처리

### Position Based Dynamics (PBD)

- 제약 기반 물리 시뮬레이션
- 거리, 부피, 충돌 제약
- VR 성능 최적화 (프레임당 10ms 미만)

## 📊 성능 지표

- **목표 FPS**: 72+ (Quest 2/3)
- **일반적인 폴리곤 수**: 씬당 ~50K
- **물리 업데이트**: 프레임당 ~8ms
- **슬라이싱 연산**: 절단당 ~15ms

## 🏗️ 프로젝트 구조

```
MeshSlicing/
├── Assets/
│   ├── Scripts/
│   │   ├── KatanaAnimation/          # 카타나 애니메이션
│   │   ├── KatanaSlice/              # 메시 슬라이싱 시스템
│   │   │   ├── KatanaBlade/          # 블레이드 관련
│   │   │   ├── KatanaCore/           # 핵심 로직
│   │   │   ├── KatanaData/           # 데이터 구조
│   │   │   └── KatanaMesh/           # 메시 처리
│   │   │       ├── Create/           # 메시 생성
│   │   │       ├── Find/             # 메시 검색
│   │   │       ├── Merge/            # 메시 병합
│   │   │       └── Separation/       # 메시 분리
│   │   └── KatanaRay/                # 레이캐스팅
│   ├── Scenes/
│   ├── Materials/
│   ├── Prefabs/
│   └── Models/
├── Packages/
└── ProjectSettings/
```

## 🐛 알려진 이슈

- 큰 폴리곤 수(>100K)는 프레임 드롭을 유발할 수 있음
- 복잡한 오목 절단은 가끔 작은 아티팩트를 생성
- 네트워크 동기화 미구현

## 🔮 향후 개선 사항

- [ ] GPU 가속 메시 슬라이싱
- [ ] 네트워크 멀티플레이어 지원
- [ ] 고급 물리 재질 (탄성, 소성)
- [ ] VR을 위한 최적화된 메모리 관리

## 📝 개발 노트

이 프로젝트는 VR 부트캠프 프로젝트의 일환으로 개발되었습니다. 주요 도전 과제는 임의의 절단면에 대해 적절한 Cap Mesh를 생성하는 것이었으며, Arc-Length 방법을 선택하기 전에 여러 삼각화 알고리즘을 구현하고 테스트해야 했습니다.

### 주요 학습 사항

- 전통적인 삼각화 알고리즘은 비평면 절단에서 종종 실패함
- VR 성능 최적화는 신중한 폴리곤 예산 관리가 필요
- 견고한 메시 슬라이싱을 위해서는 정점 처리가 중요

## 📄 라이센스

이 프로젝트는 오픈소스이지만 만약 사용할 경우 주소를 밝혀주시길 바랍니다

## 👨‍💻 개발자

**트라웃**

## 🙏 감사의 글
- Position Based Dynamics 논문
- Unity VR Best Practices 문서

## 📧 연락처

질문이나 협업 문의:
- GitHub : [@Troutverse](https://github.com/Troutverse)
- Gamil : troutverse@gamil.com

---

**참고**: 이 프로젝트는 실시간 메시 조작 및 VR 개발에 대한 탐구와 학습을 나타냅니다. 자유롭게 참고하거나 자신만의 VR 슬라이싱 구현의 시작점으로 사용하세요.
