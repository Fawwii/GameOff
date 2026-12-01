using System.Collections;
using UnityEngine;
using Zenject;

namespace DiaryPrototype
{
    [RequireComponent(typeof(CameraFocusTarget))]
    public sealed class ClockPuzzle : MonoBehaviour
    {
        private enum ClockMode
        {
            Inactive,
            Normal,
            Bearable
        }

        private const int Divisions = 12;
        private const int StartHour = 5;
        private const int StartMinute = 8;
        private const int RangeStartMinute = 8;
        private const int RangeEndMinute = 11;
        private const int TargetHour = 6;
        private const int TargetMinute = 0;

        [InjectOptional] private RenderTextureMapper _mapper;

        [SerializeField] private ClockHand _hourHand;
        [SerializeField] private ClockHand _minuteHand;

        [SerializeField] private WorldColorController _worldColor;

        [SerializeField] private GameObject _kickImage;

        [SerializeField, TextArea] private string _kickReplica;

        [SerializeField] private float _kickDuration = 3f;

        [SerializeField] private float _tickInterval = 2f;

        [SerializeField] private float _hourReturnDelay = 0.4f;

        private DiaryState _diary;
        private WorldState _world;
        private TextPanel _textPanel;
        private CameraFocusService _focusService;

        private CameraFocusTarget _focus;
        private int _hour = StartHour;
        private int _minute = StartMinute;
        private int _direction = 1;
        private float _timer;
        private bool _focused;
        private bool _finished;
        private bool _kickInProgress;
        private bool _hourBouncing;

        [Inject]
        public void Construct(DiaryState diary, WorldState world, TextPanel textPanel, CameraFocusService focusService)
        {
            _diary = diary;
            _world = world;
            _textPanel = textPanel;
            _focusService = focusService;
        }

        private void Awake()
        {
            _focus = GetComponent<CameraFocusTarget>();

            _hourHand.Setup();
            _minuteHand.Setup();
            Refresh();

            _hourHand.SetClickable(false);
            _minuteHand.SetClickable(false);

            if (_kickImage != null)
            {
                _kickImage.SetActive(false);
            }
        }

        private void OnEnable()
        {
            _focus.FocusChanged += OnFocusChanged;
            _hourHand.Clicked += OnHandClicked;
            _minuteHand.Clicked += OnHandClicked;
        }

        private void OnDisable()
        {
            _focus.FocusChanged -= OnFocusChanged;
            _hourHand.Clicked -= OnHandClicked;
            _minuteHand.Clicked -= OnHandClicked;
        }

        private void Update()
        {
            if (_finished)
            {
                return;
            }

            ClockMode mode = GetMode();
            bool runs = false;

            if (mode == ClockMode.Normal)
            {
                runs = true;
            }
            else if (mode == ClockMode.Bearable)
            {
                runs = _focused && IsHaloOnMinuteTip();
            }

            if (!runs)
            {
                return;
            }

            _timer += Time.deltaTime;
            if (_timer >= _tickInterval)
            {
                _timer = 0f;
                Step();
            }
        }

        private void OnFocusChanged(bool focused)
        {
            _focused = focused;
            SetHandsClickable(focused && !_finished);
        }

        private void OnHandClicked(ClockHand hand)
        {
            if (_finished || _kickInProgress)
            {
                return;
            }

            ClockMode mode = GetMode();
            if (mode == ClockMode.Inactive)
            {
                return;
            }

            if (!HasNoJob())
            {
                StartCoroutine(KickRoutine());
                return;
            }

            if (hand == _hourHand)
            {
                if (mode == ClockMode.Normal)
                {
                    StartCoroutine(HourBounceRoutine());
                    return;
                }

                _hour = (_hour + 1) % Divisions;
            }
            else
            {
                _minute = (_minute + 1) % Divisions;
            }

            Refresh();
            CheckTarget(mode);
        }

        private void CheckTarget(ClockMode mode)
        {
            if (_hour != TargetHour || _minute != TargetMinute)
            {
                return;
            }

            if (mode == ClockMode.Normal)
            {
                _hour = StartHour;
                _minute = StartMinute;
                _direction = 1;
                _timer = 0f;
                Refresh();
                return;
            }

            _finished = true;
            SetHandsClickable(false);
        }

        private void Step()
        {
            if (_minute <= RangeStartMinute)
            {
                _direction = 1;
            }
            else if (_minute >= RangeEndMinute)
            {
                _direction = -1;
            }

            _minute = (_minute + _direction + Divisions) % Divisions;
            Refresh();
        }

        private IEnumerator HourBounceRoutine()
        {
            if (_hourBouncing)
            {
                yield break;
            }

            _hourBouncing = true;
            _hourHand.SetDivision((_hour + 1) % Divisions);

            yield return new WaitForSeconds(_hourReturnDelay);

            _hourBouncing = false;
            _hourHand.SetDivision(_hour);
        }

        private IEnumerator KickRoutine()
        {
            _kickInProgress = true;

            if (_kickImage != null)
            {
                _kickImage.SetActive(true);
            }

            if (!string.IsNullOrEmpty(_kickReplica))
            {
                _textPanel.Show(_kickReplica, false);
            }

            yield return new WaitForSeconds(_kickDuration);

            if (_kickImage != null)
            {
                _kickImage.SetActive(false);
            }

            _textPanel.Hide();
            _kickInProgress = false;
            _focusService.Exit();
        }

        private ClockMode GetMode()
        {
            WorldEffect effect = _world.GetEffect(WorldChannel.Color);

            if (effect == WorldEffect.Full)
            {
                return ClockMode.Normal;
            }

            if (effect == WorldEffect.CursorOnly)
            {
                return ClockMode.Bearable;
            }

            return ClockMode.Inactive;
        }

        private bool HasNoJob()
        {
            WordId word;
            if (_diary.TryGetReplacement(SlotId.SecondJob, out word))
            {
                return word == WordId.SecondDontHaveAJob;
            }

            return false;
        }

        private bool IsHaloOnMinuteTip()
        {
            Camera viewCamera = Camera.main;
            if (viewCamera == null || _minuteHand.Tip == null)
            {
                return false;
            }

            Vector3 screen = viewCamera.WorldToScreenPoint(_minuteHand.Tip.position);
            if (screen.z < 0f)
            {
                return false;
            }

            Vector2 mouse = Input.mousePosition;
            float height = Screen.height;
            if (_mapper != null)
            {
                mouse = _mapper.ScreenToTexture(mouse);
                height = _mapper.TextureSize.y;
            }

            Vector2 offset = new Vector2(screen.x - mouse.x, screen.y - mouse.y);
            return offset.magnitude / height <= _worldColor.Radius;
        }

        private void Refresh()
        {
            if (!_hourBouncing)
            {
                _hourHand.SetDivision(_hour);
            }

            _minuteHand.SetDivision(_minute);
        }

        private void SetHandsClickable(bool clickable)
        {
            _hourHand.SetClickable(clickable);
            _minuteHand.SetClickable(clickable);
        }
    }
}
