using LightProto;
using System;
using MemoryPack;
using System.Collections.Generic;
using Fantasy;
using Fantasy.Pool;
using Fantasy.Network.Interface;
using Fantasy.Serialize;

#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
#pragma warning disable CS8618
#pragma warning disable CS8601 // Possible null reference assignment in generated message copies.
// ReSharper disable InconsistentNaming
// ReSharper disable CollectionNeverUpdated.Global
// ReSharper disable RedundantTypeArgumentsOfMethod
// ReSharper disable PartialTypeWithSinglePart
// ReSharper disable UnusedAutoPropertyAccessor.Global
// ReSharper disable PreferConcreteValueOverDefault
// ReSharper disable RedundantNameQualifier
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable CheckNamespace
// ReSharper disable FieldCanBeMadeReadOnly.Global
// ReSharper disable RedundantUsingDirective
// ReSharper disable ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
namespace Fantasy
{
    [Serializable]
    [ProtoContract]
    public partial class C2G_TestMessage : AMessage, IMessage
    {
        public static C2G_TestMessage Create(bool autoReturn = true)
        {
            var c2G_TestMessage = MessageObjectPool<C2G_TestMessage>.Rent();
            c2G_TestMessage.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2G_TestMessage.SetIsPool(false);
            }
            
            return c2G_TestMessage;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            Tag = default;
            MessageObjectPool<C2G_TestMessage>.Return(this);
        }

        public void CopyTo(ref C2G_TestMessage other)
        {
            if (other == null)
            {
                other = Create(false);
            }
            other.Tag = Tag;

        }

        public C2G_TestMessage DeepCopy()
        {
            var other = Create(false);
            CopyTo(ref other);
            return other;
        }
        public uint OpCode() { return OuterOpcode.C2G_TestMessage; } 
        [ProtoMember(1)]
        public string Tag { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class C2G_TestRequest : AMessage, IRequest
    {
        public static C2G_TestRequest Create(bool autoReturn = true)
        {
            var c2G_TestRequest = MessageObjectPool<C2G_TestRequest>.Rent();
            c2G_TestRequest.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2G_TestRequest.SetIsPool(false);
            }
            
            return c2G_TestRequest;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            Tag = default;
            MessageObjectPool<C2G_TestRequest>.Return(this);
        }

        public void CopyTo(ref C2G_TestRequest other)
        {
            if (other == null)
            {
                other = Create(false);
            }
            other.Tag = Tag;

        }

        public C2G_TestRequest DeepCopy()
        {
            var other = Create(false);
            CopyTo(ref other);
            return other;
        }
        public uint OpCode() { return OuterOpcode.C2G_TestRequest; } 
        [ProtoIgnore]
        public G2C_TestResponse ResponseType { get; set; }
        [ProtoMember(1)]
        public string Tag { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class G2C_TestResponse : AMessage, IResponse
    {
        public static G2C_TestResponse Create(bool autoReturn = true)
        {
            var g2C_TestResponse = MessageObjectPool<G2C_TestResponse>.Rent();
            g2C_TestResponse.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_TestResponse.SetIsPool(false);
            }
            
            return g2C_TestResponse;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            ErrorCode = 0;
            Tag = default;
            MessageObjectPool<G2C_TestResponse>.Return(this);
        }

        public void CopyTo(ref G2C_TestResponse other)
        {
            if (other == null)
            {
                other = Create(false);
            }
            other.ErrorCode = ErrorCode;
            other.Tag = Tag;

        }

        public G2C_TestResponse DeepCopy()
        {
            var other = Create(false);
            CopyTo(ref other);
            return other;
        }
        public uint OpCode() { return OuterOpcode.G2C_TestResponse; } 
        [ProtoMember(2)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public string Tag { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class C2G_EnterGameRequest : AMessage, IRequest
    {
        public static C2G_EnterGameRequest Create(bool autoReturn = true)
        {
            var c2G_EnterGameRequest = MessageObjectPool<C2G_EnterGameRequest>.Rent();
            c2G_EnterGameRequest.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2G_EnterGameRequest.SetIsPool(false);
            }
            
            return c2G_EnterGameRequest;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            Name = default;
            SpawnX = default;
            SpawnY = default;
            SpawnZ = default;
            MessageObjectPool<C2G_EnterGameRequest>.Return(this);
        }

        public void CopyTo(ref C2G_EnterGameRequest other)
        {
            if (other == null)
            {
                other = Create(false);
            }
            other.Name = Name;
            other.SpawnX = SpawnX;
            other.SpawnY = SpawnY;
            other.SpawnZ = SpawnZ;

        }

        public C2G_EnterGameRequest DeepCopy()
        {
            var other = Create(false);
            CopyTo(ref other);
            return other;
        }
        public uint OpCode() { return OuterOpcode.C2G_EnterGameRequest; } 
        [ProtoIgnore]
        public G2C_EnterGameResponse ResponseType { get; set; }
        [ProtoMember(1)]
        public string Name { get; set; }
        [ProtoMember(2)]
        public int SpawnX { get; set; }
        [ProtoMember(3)]
        public int SpawnY { get; set; }
        [ProtoMember(4)]
        public int SpawnZ { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class G2C_EnterGameResponse : AMessage, IResponse
    {
        public static G2C_EnterGameResponse Create(bool autoReturn = true)
        {
            var g2C_EnterGameResponse = MessageObjectPool<G2C_EnterGameResponse>.Rent();
            g2C_EnterGameResponse.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_EnterGameResponse.SetIsPool(false);
            }
            
            return g2C_EnterGameResponse;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            ErrorCode = 0;
            FrameID = default;
            UnitId = default;
            MessageObjectPool<G2C_EnterGameResponse>.Return(this);
        }

        public void CopyTo(ref G2C_EnterGameResponse other)
        {
            if (other == null)
            {
                other = Create(false);
            }
            other.ErrorCode = ErrorCode;
            other.FrameID = FrameID;
            other.UnitId = UnitId;

        }

        public G2C_EnterGameResponse DeepCopy()
        {
            var other = Create(false);
            CopyTo(ref other);
            return other;
        }
        public uint OpCode() { return OuterOpcode.G2C_EnterGameResponse; } 
        [ProtoMember(3)]
        public uint ErrorCode { get; set; }
        [ProtoMember(1)]
        public int FrameID { get; set; }
        [ProtoMember(2)]
        public long UnitId { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class G2C_UnitJoin : AMessage, IMessage
    {
        public static G2C_UnitJoin Create(bool autoReturn = true)
        {
            var g2C_UnitJoin = MessageObjectPool<G2C_UnitJoin>.Rent();
            g2C_UnitJoin.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_UnitJoin.SetIsPool(false);
            }
            
            return g2C_UnitJoin;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            foreach (var __t in Units) __t.Dispose();
            Units.Clear();
            EffectiveFrameID = default;
            MessageObjectPool<G2C_UnitJoin>.Return(this);
        }

        public void CopyTo(ref G2C_UnitJoin other)
        {
            if (other == null)
            {
                other = Create(false);
            }
            other.Units = new List<_Unit>(Units.Count);
            foreach (var __item in Units) other.Units.Add(__item.DeepCopy());
            other.EffectiveFrameID = EffectiveFrameID;

        }

        public G2C_UnitJoin DeepCopy()
        {
            var other = Create(false);
            CopyTo(ref other);
            return other;
        }
        public uint OpCode() { return OuterOpcode.G2C_UnitJoin; } 
        [ProtoMember(1)]
        public List<_Unit> Units { get; set; } = new List<_Unit>();
        [ProtoMember(2)]
        public int EffectiveFrameID { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class G2C_UnitOff : AMessage, IMessage
    {
        public static G2C_UnitOff Create(bool autoReturn = true)
        {
            var g2C_UnitOff = MessageObjectPool<G2C_UnitOff>.Rent();
            g2C_UnitOff.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_UnitOff.SetIsPool(false);
            }
            
            return g2C_UnitOff;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            foreach (var __t in Units) __t.Dispose();
            Units.Clear();
            EffectiveFrameID = default;
            MessageObjectPool<G2C_UnitOff>.Return(this);
        }

        public void CopyTo(ref G2C_UnitOff other)
        {
            if (other == null)
            {
                other = Create(false);
            }
            other.Units = new List<_Unit>(Units.Count);
            foreach (var __item in Units) other.Units.Add(__item.DeepCopy());
            other.EffectiveFrameID = EffectiveFrameID;

        }

        public G2C_UnitOff DeepCopy()
        {
            var other = Create(false);
            CopyTo(ref other);
            return other;
        }
        public uint OpCode() { return OuterOpcode.G2C_UnitOff; } 
        [ProtoMember(1)]
        public List<_Unit> Units { get; set; } = new List<_Unit>();
        [ProtoMember(2)]
        public int EffectiveFrameID { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class _Unit : AMessage, IDisposable
    {
        public static _Unit Create(bool autoReturn = true)
        {
            var _Unit = MessageObjectPool<_Unit>.Rent();
            _Unit.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                _Unit.SetIsPool(false);
            }
            
            return _Unit;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            UnitId = default;
            UserName = default;
            SpawnX = default;
            SpawnY = default;
            SpawnZ = default;
            MessageObjectPool<_Unit>.Return(this);
        }

        public void CopyTo(ref _Unit other)
        {
            if (other == null)
            {
                other = Create(false);
            }
            other.UnitId = UnitId;
            other.UserName = UserName;
            other.SpawnX = SpawnX;
            other.SpawnY = SpawnY;
            other.SpawnZ = SpawnZ;

        }

        public _Unit DeepCopy()
        {
            var other = Create(false);
            CopyTo(ref other);
            return other;
        }
        [ProtoMember(1)]
        public long UnitId { get; set; }
        [ProtoMember(2)]
        public string UserName { get; set; }
        [ProtoMember(3)]
        public int SpawnX { get; set; }
        [ProtoMember(4)]
        public int SpawnY { get; set; }
        [ProtoMember(5)]
        public int SpawnZ { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class G2C_FrameMessage : AMessage, IMessage
    {
        public static G2C_FrameMessage Create(bool autoReturn = true)
        {
            var g2C_FrameMessage = MessageObjectPool<G2C_FrameMessage>.Rent();
            g2C_FrameMessage.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_FrameMessage.SetIsPool(false);
            }
            
            return g2C_FrameMessage;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            foreach (var __t in Command) __t.Dispose();
            Command.Clear();
            ServerFrameID = default;
            MessageObjectPool<G2C_FrameMessage>.Return(this);
        }

        public void CopyTo(ref G2C_FrameMessage other)
        {
            if (other == null)
            {
                other = Create(false);
            }
            other.Command = new List<OneFrameAllUnitCommands>(Command.Count);
            foreach (var __item in Command) other.Command.Add(__item.DeepCopy());
            other.ServerFrameID = ServerFrameID;

        }

        public G2C_FrameMessage DeepCopy()
        {
            var other = Create(false);
            CopyTo(ref other);
            return other;
        }
        public uint OpCode() { return OuterOpcode.G2C_FrameMessage; } 
        [ProtoMember(1)]
        public List<OneFrameAllUnitCommands> Command { get; set; } = new List<OneFrameAllUnitCommands>();
        [ProtoMember(2)]
        public int ServerFrameID { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class C2G_FrameMessage : AMessage, IMessage
    {
        public static C2G_FrameMessage Create(bool autoReturn = true)
        {
            var c2G_FrameMessage = MessageObjectPool<C2G_FrameMessage>.Rent();
            c2G_FrameMessage.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2G_FrameMessage.SetIsPool(false);
            }
            
            return c2G_FrameMessage;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            if (Command != null)
            {
                Command.Dispose();
                Command = null;
            }
            LastProcessedFrameID = default;
            MessageObjectPool<C2G_FrameMessage>.Return(this);
        }

        public void CopyTo(ref C2G_FrameMessage other)
        {
            if (other == null)
            {
                other = Create(false);
            }
            other.Command = Command?.DeepCopy();
            other.LastProcessedFrameID = LastProcessedFrameID;

        }

        public C2G_FrameMessage DeepCopy()
        {
            var other = Create(false);
            CopyTo(ref other);
            return other;
        }
        public uint OpCode() { return OuterOpcode.C2G_FrameMessage; } 
        [ProtoMember(1)]
        public UnitFrameCommand Command { get; set; }
        [ProtoMember(2)]
        public int LastProcessedFrameID { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class UnitFrameCommand : AMessage, IDisposable
    {
        public static UnitFrameCommand Create(bool autoReturn = true)
        {
            var unitFrameCommand = MessageObjectPool<UnitFrameCommand>.Rent();
            unitFrameCommand.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                unitFrameCommand.SetIsPool(false);
            }
            
            return unitFrameCommand;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            UnitId = default;
            CommandType = default;
            X = default;
            Y = default;
            Z = default;
            InputSequence = default;
            MessageObjectPool<UnitFrameCommand>.Return(this);
        }

        public void CopyTo(ref UnitFrameCommand other)
        {
            if (other == null)
            {
                other = Create(false);
            }
            other.UnitId = UnitId;
            other.CommandType = CommandType;
            other.X = X;
            other.Y = Y;
            other.Z = Z;
            other.InputSequence = InputSequence;

        }

        public UnitFrameCommand DeepCopy()
        {
            var other = Create(false);
            CopyTo(ref other);
            return other;
        }
        [ProtoMember(1)]
        public long UnitId { get; set; }
        [ProtoMember(2)]
        public int CommandType { get; set; }
        [ProtoMember(3)]
        public int X { get; set; }
        [ProtoMember(4)]
        public int Y { get; set; }
        [ProtoMember(5)]
        public int Z { get; set; }
        [ProtoMember(6)]
        public long InputSequence { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class OneFrameAllUnitCommands : AMessage, IDisposable
    {
        public static OneFrameAllUnitCommands Create(bool autoReturn = true)
        {
            var oneFrameAllUnitCommands = MessageObjectPool<OneFrameAllUnitCommands>.Rent();
            oneFrameAllUnitCommands.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                oneFrameAllUnitCommands.SetIsPool(false);
            }
            
            return oneFrameAllUnitCommands;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            foreach (var __t in Commands) __t.Dispose();
            Commands.Clear();
            FrameID = default;
            MessageObjectPool<OneFrameAllUnitCommands>.Return(this);
        }

        public void CopyTo(ref OneFrameAllUnitCommands other)
        {
            if (other == null)
            {
                other = Create(false);
            }
            other.Commands = new List<UnitFrameCommand>(Commands.Count);
            foreach (var __item in Commands) other.Commands.Add(__item.DeepCopy());
            other.FrameID = FrameID;

        }

        public OneFrameAllUnitCommands DeepCopy()
        {
            var other = Create(false);
            CopyTo(ref other);
            return other;
        }
        [ProtoMember(1)]
        public List<UnitFrameCommand> Commands { get; set; } = new List<UnitFrameCommand>();
        [ProtoMember(2)]
        public int FrameID { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class C2G_ClientQuit : AMessage, IRequest
    {
        public static C2G_ClientQuit Create(bool autoReturn = true)
        {
            var c2G_ClientQuit = MessageObjectPool<C2G_ClientQuit>.Rent();
            c2G_ClientQuit.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                c2G_ClientQuit.SetIsPool(false);
            }
            
            return c2G_ClientQuit;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            UnitID = default;
            MessageObjectPool<C2G_ClientQuit>.Return(this);
        }

        public void CopyTo(ref C2G_ClientQuit other)
        {
            if (other == null)
            {
                other = Create(false);
            }
            other.UnitID = UnitID;

        }

        public C2G_ClientQuit DeepCopy()
        {
            var other = Create(false);
            CopyTo(ref other);
            return other;
        }
        public uint OpCode() { return OuterOpcode.C2G_ClientQuit; } 
        [ProtoIgnore]
        public G2C_ClientQuitResponse ResponseType { get; set; }
        [ProtoMember(1)]
        public long UnitID { get; set; }
    }
    [Serializable]
    [ProtoContract]
    public partial class G2C_ClientQuitResponse : AMessage, IResponse
    {
        public static G2C_ClientQuitResponse Create(bool autoReturn = true)
        {
            var g2C_ClientQuitResponse = MessageObjectPool<G2C_ClientQuitResponse>.Rent();
            g2C_ClientQuitResponse.AutoReturn = autoReturn;
            
            if (!autoReturn)
            {
                g2C_ClientQuitResponse.SetIsPool(false);
            }
            
            return g2C_ClientQuitResponse;
        }
        
        public void Return()
        {
            if (!AutoReturn)
            {
                SetIsPool(true);
                AutoReturn = true;
            }
            else if (!IsPool())
            {
                return;
            }
            Dispose();
        }

        public void Dispose()
        {
            if (!IsPool()) return; 
            ErrorCode = 0;
            MessageObjectPool<G2C_ClientQuitResponse>.Return(this);
        }

        public void CopyTo(ref G2C_ClientQuitResponse other)
        {
            if (other == null)
            {
                other = Create(false);
            }
            other.ErrorCode = ErrorCode;

        }

        public G2C_ClientQuitResponse DeepCopy()
        {
            var other = Create(false);
            CopyTo(ref other);
            return other;
        }
        public uint OpCode() { return OuterOpcode.G2C_ClientQuitResponse; } 
        [ProtoMember(1)]
        public uint ErrorCode { get; set; }
    }
}