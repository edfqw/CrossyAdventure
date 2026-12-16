using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossyAdventure2
{

        public enum PlayerAnimationState

        {

            Idle,

            Moving,

            Landing,

            Falling,

            Dying,

            Dead

        }

        /// <summary>

        /// Управляет состояниями и временем анимаций игрока.

        /// </summary>

        public class PlayerAnimationController

        {

            private float animationTimer;

            private float animationDuration;

            private PlayerAnimationState currentState;

            public PlayerAnimationState CurrentState

            {

                get { return currentState; }

            }

            public float Progress

            {

                get

                {

                    if (animationDuration <= 0f)

                        return 1f;

                    return Math.Min(animationTimer / animationDuration, 1f);

                }

            }

            public bool IsFinished

            {

                get

                {

                    return currentState == PlayerAnimationState.Dead;

                }

            }

            public PlayerAnimationController()

            {

                Reset();

            }

            public void StartMove()

            {

                if (IsTerminal())

                    return;

                StartAnimation(PlayerAnimationState.Moving, 0.18f);

            }

            public void StartLanding()

            {

                if (IsTerminal())

                    return;

                StartAnimation(PlayerAnimationState.Landing, 0.14f);

            }

            public void StartFalling()

            {

                if (IsTerminal())

                    return;

                StartAnimation(PlayerAnimationState.Falling, 0.7f);

            }

            public void StartDeath()

            {

                if (IsTerminal())

                    return;

                StartAnimation(PlayerAnimationState.Dying, 0.55f);

            }

            private void StartAnimation(

            PlayerAnimationState state,

            float duration)

            {

                currentState = state;

                animationTimer = 0f;

                animationDuration = duration;

            }

            public void Update(float deltaTime)

            {

                if (deltaTime <= 0f || currentState == PlayerAnimationState.Idle ||

                currentState == PlayerAnimationState.Dead)

                    return;

                animationTimer += deltaTime;

                if (animationTimer < animationDuration)

                    return;

                if (currentState == PlayerAnimationState.Dying ||

                currentState == PlayerAnimationState.Falling)

                {

                    currentState = PlayerAnimationState.Dead;

                }

                else

                {

                    currentState = PlayerAnimationState.Idle;

                }

                animationTimer = 0f;

                animationDuration = 0f;

            }

            private bool IsTerminal()

            {

                return currentState == PlayerAnimationState.Dying ||

                currentState == PlayerAnimationState.Falling ||

                currentState == PlayerAnimationState.Dead;

            }

            public void Reset()

            {

                currentState = PlayerAnimationState.Idle;

                animationTimer = 0f;

                animationDuration = 0f;

            }

        }

    }